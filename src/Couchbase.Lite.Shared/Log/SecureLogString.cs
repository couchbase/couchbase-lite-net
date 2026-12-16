//
// SecureLogString.cs
//
// Copyright (c) 2016 Couchbase, Inc All rights reserved.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
// http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
//

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Couchbase.Lite.Internal.Serialization;

namespace Couchbase.Lite.Logging;

internal enum LogMessageSensitivity
{
    SystemData = 1,
    UserData,
    MetaData
}

internal abstract class SecureLogItem(LogMessageSensitivity sensitivity)
{
    private const int CharLimit = 100;

    private static bool ShouldTag(LogMessageSensitivity sensitivity) =>
#if COUCHBASE_ENTERPRISE
        sensitivity == LogMessageSensitivity.UserData && LogSinks.Tagging.HasFlag(LogTag.UserData);
#else
        false;
#endif

    protected bool IsTagged => ShouldTag(sensitivity);

    protected string Wrap(string input) => IsTagged ? $"<ud>{input}</ud>" : input;

    /// <summary>
    /// Tags text as user data (if tagging is on) without truncating it, for text that is handed to
    /// LiteCore (e.g. in an error), where it will be logged without passing through here again
    /// </summary>
    internal static string TagUserData(string input) =>
        ShouldTag(LogMessageSensitivity.UserData) ? $"<ud>{input}</ud>" : input;

    protected string Process(string input, bool truncate = true)
    {
        var retVal = truncate && input.Length > CharLimit ? $"{new string([.. input.Take(CharLimit)])}..." : input;
        return Wrap(retVal);
    }
}

internal sealed class SecureLogString : SecureLogItem
{
    private readonly byte[]? _bytes;
    private readonly object? _obj;
    private readonly Exception? _exception;

    private string String
    {
        get {
            if (field == null) {
                if (_bytes != null) {
                    field = Process(Encoding.UTF8.GetString(_bytes));
                } else if (_exception != null) {
                    field = FormatException(_exception);
                } else if (_obj != null) {
                    field = Process(_obj.ToString() ?? "(null)");
                } else {
                    throw new InvalidOperationException("No value provided in SecureLogString");
                }
            }

            return field;
        }
    }

    public SecureLogString(string str, LogMessageSensitivity sensitivityLevel) : base(sensitivityLevel)
    {
        String = Process(str);
    }

    public SecureLogString(byte[] utf8Bytes, LogMessageSensitivity sensitivityLevel) : base(sensitivityLevel)
    {
        _bytes = utf8Bytes;
    }

    public SecureLogString(Exception exception, LogMessageSensitivity sensitivityLevel) : base(sensitivityLevel)
    {
        _exception = exception;
    }

    public SecureLogString(object obj, LogMessageSensitivity sensitivityLevel) : base(sensitivityLevel)
    {
        _obj = obj;
    }

    public override string ToString() => String;

    // Exceptions are never truncated.  When tagging, only the messages are tagged, since they can contain
    // anything (except those built from LiteCore's own text, which LiteCore has already tagged).  The types,
    // error codes and stack traces carry no user data and stay readable in redacted logs
    private string FormatException(Exception e)
    {
        if (!IsTagged) {
            return e.ToString();
        }

        var sb = new StringBuilder();
        AppendException(e, sb);
        return sb.ToString();
    }

    private void AppendException(Exception e, StringBuilder sb)
    {
        var message = e is CouchbaseException { MessageIsFromLiteCore: true } ? e.Message : Wrap(e.Message);
        sb.Append(e.GetType().FullName).Append(": ").Append(message);
        if (e is CouchbaseException cbe) {
            sb.Append($" [{cbe.Domain}/{cbe.Error}]");
        }

        IEnumerable<Exception> inners = e is AggregateException ae
            ? ae.InnerExceptions
            : e.InnerException != null ? [e.InnerException] : [];
        foreach (var inner in inners) {
            sb.Append(" ---> ");
            AppendException(inner, sb);
        }

        if (e.StackTrace != null) {
            sb.AppendLine().Append(e.StackTrace);
        }
    }
}

internal sealed class SecureLogJsonString(object input, LogMessageSensitivity sensitivityLevel) : SecureLogItem(sensitivityLevel)
{
    private readonly object? _object = input;

    private string String
    {
        get {
            field ??= Process(CouchbaseJson.SerializeLenient(_object));
            return field;
        }
    }

    public override string ToString() => String;
}

// 
//  LogTag.cs
// 
//  Copyright (c) 2026 Couchbase, Inc All rights reserved.
// 
//  Licensed under the Apache License, Version 2.0 (the "License");
//  you may not use this file except in compliance with the License.
//  You may obtain a copy of the License at
// 
//  http://www.apache.org/licenses/LICENSE-2.0
// 
//  Unless required by applicable law or agreed to in writing, software
//  distributed under the License is distributed on an "AS IS" BASIS,
//  WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//  See the License for the specific language governing permissions and
//  limitations under the License.
// 

#if COUCHBASE_ENTERPRISE

using System;

namespace Couchbase.Lite.Logging;

/// <summary>
/// Categories of data that Couchbase Lite can tag in its log messages.
/// </summary>
/// <remarks>Enterprise Edition only.</remarks>
[Flags]
public enum LogTag : byte
{
    /// <summary>
    /// No data is tagged.
    /// </summary>
    None = 0,

    /// <summary>
    /// Data that has a fair likelihood of containing information that is sensitive to the app's users,
    /// such as document IDs, document content, query text and usernames.  Tagged with
    /// &lt;ud&gt; and &lt;/ud&gt;.
    /// </summary>
    UserData = 0x01
}

#endif

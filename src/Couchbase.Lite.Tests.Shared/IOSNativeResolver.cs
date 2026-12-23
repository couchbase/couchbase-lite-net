//
//  IOSNativeResolver.cs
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

#if NET6_0_OR_GREATER
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using LiteCore;

namespace Test;

// DllImport resolvers are per-assembly.  The library registers one for itself in
// Native's static constructor, but the P/Invokes declared directly in the tests
// (TestNative) live in the test assembly and need the same mapping on iOS, where
// LiteCore ships as a framework rather than a loose dylib.
internal static class IOSNativeResolver
{
    [ModuleInitializer]
    internal static void Register()
    {
        if (!OperatingSystem.IsIOS()) {
            return;
        }

        NativeLibrary.SetDllImportResolver(typeof(IOSNativeResolver).Assembly, (libraryName, _, _) =>
        {
            if (libraryName == Constants.DllName) {
                libraryName = "@rpath/LiteCore.framework/LiteCore";
            }

            return NativeLibrary.Load(libraryName);
        });
    }
}
#endif

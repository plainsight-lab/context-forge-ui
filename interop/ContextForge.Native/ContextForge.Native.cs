// Copyright (c) 2026 PlainSight Labs
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.InteropServices;

namespace ContextForge.Native;

/// <summary>
/// P/Invoke bindings to Context-Forge Core C ABI.
/// </summary>
public static class NativeInterop
{
    private const string LibraryName = "context_forge_core";

    // Example P/Invoke declaration (not yet implemented):
    //
    // [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    // private static extern IntPtr cf_get_version_string();
    //
    // public static string GetCoreVersion()
    // {
    //     IntPtr ptr = cf_get_version_string();
    //     return Marshal.PtrToStringAnsi(ptr) ?? "unknown";
    // }

    /// <summary>
    /// Placeholder method. Will return core version once native interop is wired up.
    /// </summary>
    public static string GetCoreVersion()
    {
        // TODO: Call cf_get_version_string() via P/Invoke
        return "0.1.0 (native interop not yet wired)";
    }
}

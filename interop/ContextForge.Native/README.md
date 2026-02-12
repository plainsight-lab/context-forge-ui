# ContextForge.Native

This directory contains P/Invoke bindings to the Context-Forge Core C ABI.

## Purpose

Context-Forge UI communicates with the C++ substrate engine via a thin C ABI layer. This namespace provides managed wrappers for the native functions.

## Current State

Version 0.1.0 provides only a placeholder example.

Future versions will expose:

- `cf_get_version_string()` - Get core engine version
- Additional substrate APIs as they are defined

## Usage

```csharp
using ContextForge.Native;

string version = NativeInterop.GetCoreVersion();
Console.WriteLine($"Core version: {version}");
```

## Platform Considerations

- **Windows**: Native DLL must be in the application directory or on PATH
- **macOS**: Native dylib must be in the application bundle or in a system library path

For bundled deployment, native libraries will be embedded in the application package.

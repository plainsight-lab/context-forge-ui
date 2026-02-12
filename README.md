# Context-Forge UI

**Version:** 0.1.0
**License:** Apache 2.0

## Overview

Context-Forge UI is the .NET MAUI-based user interface for Context-Forge. It provides a cross-platform desktop application shell that communicates with the C++ substrate engine via a thin C ABI layer.

## Purpose

- **Cross-platform UI**: Single codebase for Windows and macOS
- **Native interop**: P/Invoke bindings to Context-Forge Core C ABI
- **Staged workflow**: Visual interface for staging, diffing, and semantic operations
- **No sidecars**: Core engine is bundled into the application

## Architecture

See [docs/architecture.md](docs/architecture.md) for integration details.

## Build Requirements

- **.NET SDK 9.0** or later (LTS recommended)
- **.NET MAUI workload**:
  ```bash
  dotnet workload install maui
  ```
- **Platform-specific SDKs**:
  - Windows: Windows 10 SDK (10.0.19041.0 or later)
  - macOS: Xcode 15+ with macOS SDK

## Building

### Restore dependencies

```bash
dotnet restore
```

### Build

```bash
dotnet build src/ContextForge.UI/ContextForge.UI.csproj -c Release
```

### Run

```bash
dotnet run --project src/ContextForge.UI/ContextForge.UI.csproj
```

## Platform Notes

### Windows

Build and run from PowerShell or Command Prompt:

```powershell
dotnet run --project src/ContextForge.UI/ContextForge.UI.csproj -f net9.0-windows10.0.19041.0
```

### macOS

Build and run from Terminal:

```bash
dotnet run --project src/ContextForge.UI/ContextForge.UI.csproj -f net9.0-maccatalyst
```

## Native Interop

The `interop/ContextForge.Native/` directory contains placeholder P/Invoke bindings for the Context-Forge Core C ABI.

Currently, this is a stub. Future versions will call `cf_get_version_string()` and other core APIs.

## License

Licensed under the Apache License, Version 2.0. See [LICENSE](LICENSE) and [NOTICE](NOTICE).

For licensing details and proprietary extension model, see [docs/licensing.md](docs/licensing.md).

## Copyright

Copyright (c) 2026 PlainSight Labs

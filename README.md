<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="./cf_logo_dark.svg" />
    <img src="./cf_logo_light.svg" alt="Context-Forge" width="160" />
  </picture>
</p>

# Context-Forge UI

Desktop interface for structured research, simulation, and constrained reasoning.

Context-Forge UI is the .NET MAUI application for Context-Forge. It provides the instrument panel, reasoning surface, and constraint layer that make high-stakes analysis visible to the human operator.

It is designed to:
- Present reasoning blocks, constraints, and simulation branches as inspectable, traceable artifacts
- Display assumption lineage, confidence values, and constraint state inline
- Enforce a staged write model — no change reaches disk without explicit human review
- Communicate with the C++ substrate engine in-process via P/Invoke — no sidecars
- Maintain identical behavior across Windows and macOS

This project is governance infrastructure. It is not an AI agent shell.

---

## Philosophy

Context-Forge exists to make correct judgment cheaper.

Not faster. Not easier.

The interface follows a strict posture:
- Structure is declared, not inferred.
- Provenance is visible on every output.
- Assumptions are labeled and traceable.
- Authority remains with the human — the system informs, it does not decide.
- Deliberate friction is a design feature, not a defect.

Every conclusion remains human-owned.

No autonomous action occurs.

---

## Why Apache 2.0?

This project is licensed under the Apache License 2.0.

We chose Apache over MIT because:
- It includes an explicit patent grant.
- It includes patent retaliation protections.
- It remains fully permissive and commercial-friendly.
- It supports ecosystem growth without copyleft constraints.

You are free to:
- Use
- Modify
- Embed
- Commercialize
- Fork

The UI layer is infrastructure, not a product trap. Proprietary extensions may be built against the public API surface without modification of the core.

---

## Architecture Overview

The system is layered around three explicit boundaries.

### 1. UI Layer (.NET MAUI)

Views, ViewModels, and application services.

- XAML-based instrument panel with three-column layout
- Data binding and UI state in ViewModels
- Platform services (file pickers, dialogs) isolated to the Services layer

---

### 2. Interop Layer (P/Invoke)

Managed bindings for the Context-Forge Core C ABI.

- Marshaling logic for strings, structs, and callbacks
- Error handling and resource lifetime management
- No COM, no C++/CLI — thin C ABI only

---

### 3. Native Layer (Context-Forge Core)

The C++ substrate engine (separate repository).

- Semantic indexing, staging, and storage
- Exposes a stable C ABI for managed interop
- Bundled in-process — no sidecar

---

### Staged Write Model

The UI enforces a write discipline:

1. User initiates change
2. Change is staged — not yet committed to disk
3. Semantic diff is computed and displayed
4. User reviews and approves
5. Change is committed to source files
6. Semantic store is updated

No change reaches the source without explicit human review.

---

## Project Structure

```text
context-forge-ui/
├── src/ContextForge.UI/
│   ├── Platforms/
│   │   ├── MacCatalyst/    # Mac Catalyst shell, AppDelegate, Program
│   │   └── Windows/        # Windows shell
│   ├── Resources/
│   │   ├── Fonts/          # Playfair Display, Spectral, JetBrains Mono (bundled)
│   │   ├── Images/         # cf_symbol.svg — brand mark
│   │   └── Styles/         # Colors.xaml (brand tokens), Styles.xaml
│   ├── App.xaml            # Application definition
│   └── MainPage.xaml       # Three-column instrument panel
├── interop/
│   └── ContextForge.Native/  # P/Invoke bindings to Core C ABI (stub)
├── docs/                   # Architecture, brand guide, licensing
├── global.json             # .NET SDK version pin (9.0)
└── Directory.Build.props   # Shared build configuration
```

## Current Phase — v0.1.0

**Status:** Instrument panel scaffold complete. Native interop is a labeled stub. Semantic engine not yet integrated.

### Component Status

| Component | Status | Notes |
|---|---|---|
| Three-column instrument panel | ✅ | Top bar, left / center / right panels, input bar |
| Brand fonts | ✅ | Playfair Display, Spectral, JetBrains Mono bundled |
| Color token system | ✅ | Full brand palette in `Colors.xaml` |
| Constraint blocks (rust) | ✅ | Left panel sections + center inline annotations |
| Hypothesis / simulation blocks (navy) | ✅ | Center reasoning surface |
| Decision trace panel | ✅ | Right panel: confidence, sources, human authority |
| Mac Catalyst target | ✅ | Builds and launches as `.app` bundle |
| Windows target | ✅ | Builds and runs via `dotnet run` |
| Native interop (P/Invoke) | Stub | Labeled; no Core library linked; fails explicitly if called |
| Live semantic engine | Not started | Requires Context-Forge Core |
| File browser / editor views | Not started | Planned v0.2 |
| Staging workflow UI | Not started | Planned v0.2 |

The stub interop layer is explicitly labeled and isolated. It does not simulate or approximate real behavior. Production paths that require the Core engine will fail explicitly when the library is absent — not silently degrade.

---

## Non-Goals

- Web UI
- Mobile targets (iOS, Android)
- Electron or web-based runtime
- Sidecar or out-of-process architecture
- Autonomous or agentic behavior of any kind

This is a desktop instrument. It amplifies human judgment. It does not replace it.

---

## Building

### Prerequisites

- **.NET SDK 9.0** — version pinned via `global.json`; install from [dotnet.microsoft.com](https://dotnet.microsoft.com/download)
- **.NET MAUI workload**:
  ```bash
  dotnet workload install maui
  ```
- **Platform SDKs**:
  - macOS: Xcode 16+ — run `xcodebuild -runFirstLaunch` once after a fresh install
  - Windows: Windows 10 SDK (10.0.19041.0 or later)

### SDK Version Governance

`global.json` pins the .NET SDK version. This guarantees a clean checkout builds with the same toolchain regardless of when or where the build runs. The MAUI workload version resolves deterministically from the pinned SDK.

Do not modify `global.json` without an explicit version change intent declaration.

### Build Instructions

#### macOS

```bash
dotnet build src/ContextForge.UI/ContextForge.UI.csproj \
  -p:TargetFrameworks=net9.0-maccatalyst \
  -c Debug
```

#### Windows

```powershell
dotnet build src/ContextForge.UI/ContextForge.UI.csproj `
  -p:TargetFrameworks=net9.0-windows10.0.19041.0 `
  -c Debug
```

On macOS, always exclude the Windows TFM explicitly. The Windows target will not configure on a macOS host.

---

## Running

Mac Catalyst apps must be launched as an `.app` bundle — `dotnet run` does not produce a runnable result for this target.

#### macOS

```bash
open src/ContextForge.UI/bin/Debug/net9.0-maccatalyst/maccatalyst-arm64/ContextForge.UI.app
```

#### Windows

```powershell
dotnet run --project src/ContextForge.UI/ContextForge.UI.csproj `
  -f net9.0-windows10.0.19041.0
```

---

## Instrument Posture

This project embodies a simple principle:

Structure first.
Model assistance second.
Human authority always.

The interface can surface LLM-generated reasoning blocks, but:
- All output is treated as advisory until reviewed.
- No claim is accepted without traceable provenance.
- No action is taken without explicit human confirmation.
- Constraints are enforced visually and structurally — not inferred.

---

## Roadmap

### v0.1.0 ✅ Complete

- Three-column instrument panel (top bar, left/center/right, input bar)
- Brand fonts bundled: Playfair Display, Spectral, JetBrains Mono
- Color token system (`Colors.xaml`) — full brand palette
- Constraint, hypothesis, and assumption block rendering
- Decision trace panel (confidence, sources, simulation basis, human authority)
- Mac Catalyst and Windows targets building and running
- Stub native interop layer (P/Invoke declarations; no Core dependency)
- Documentation: architecture, brand guide, licensing

### v0.2 (Planned)

- File browser and editor views
- Semantic diff visualization
- Staging workflow UI (stage → diff → review → commit)
- Real P/Invoke wiring to Context-Forge Core
- Live session identity (replace hardcoded session ID)

### v1.0 (Planned)

- Full integration with Context-Forge Core semantic engine
- Constraint annotation and hypothesis block generation from live analysis
- Provenance trace populated from Core decision records
- Production-grade error surfaces and explicit failure modes

---

## Contributing

Contributions are welcome if they preserve:
- Determinism
- Platform parity (Windows and macOS)
- Explicit failure surfaces — no silent fallbacks
- Clear architectural boundaries between UI, interop, and native layers
- Brand fidelity (see [docs/brand-guide.md](docs/brand-guide.md))

Please avoid:
- Sidecar or out-of-process dependencies
- Web runtime dependencies
- Silent fallbacks or partial-success stubs in production paths
- Platform-specific behavior in core workflows
- Anthropomorphic UI patterns

All contributions must align with the governance posture described in [docs/architecture.md](docs/architecture.md).

---

## License

This project is licensed under the Apache License, Version 2.0.

Copyright (c) 2026 PlainSight Lab

See [LICENSE](LICENSE) and [NOTICE](NOTICE) for full terms.

For licensing details and the proprietary extension model, see [docs/licensing.md](docs/licensing.md).

**Asset Exception**

The following assets are not licensed under Apache 2.0 and remain copyrighted:
- `cf_logo_light.svg`
- `cf_logo_dark.svg`
- `src/ContextForge.UI/Resources/appicon.svg`
- `src/ContextForge.UI/Resources/appiconfg.svg`
- `src/ContextForge.UI/Resources/Images/cf_symbol.svg`

These files are provided for use within this repository only and may not be redistributed, modified, or used to imply affiliation without explicit written permission from PlainSight Lab.

All other source code and documentation are licensed under Apache 2.0 unless otherwise stated.

---

## Final Note

This is not an AI assistant with a window.

It is an instrument for structured reasoning — one that:
- Displays what is known
- Marks what is assumed
- Surfaces what is contested
- Refuses to act without human authority

The interface informs. It does not decide.

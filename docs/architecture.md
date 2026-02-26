# Context-Forge UI Architecture

## Overview

Context-Forge UI is a cross-platform Avalonia 11 application that provides the user interface for Context-Forge. It communicates with the C++ substrate engine (Context-Forge Core) via a thin C ABI layer.

## Design Principles

### Single Bundled Application

- No sidecar processes
- Core engine is embedded as a native library
- All communication is in-process via P/Invoke

### Thin C ABI Boundary

- Managed UI layer calls native core via P/Invoke
- C ABI is minimal and stable
- Complex objects are marshaled explicitly
- No COM, no C++/CLI

### Staged Write Model

UI enforces the staged write workflow:

1. User initiates change
2. Change is staged (not yet committed to disk)
3. Semantic diff is computed and displayed
4. User reviews and approves
5. Change is committed to source files
6. Semantic store is updated

### Platform Parity

UI targets Windows and macOS with identical functionality:

- No platform-specific features in core workflows
- Platform differences isolated to shell integration
- Behavior is deterministic across platforms

## Component Structure

### Interop Layer (P/Invoke)

- **ContextForge.Native**: Managed wrappers for C ABI
- Marshaling logic for strings, structs, and callbacks
- Error handling and resource lifetime management

### Native Layer (Context-Forge Core)

- C++ substrate engine (separate repository)
- Exposes C ABI for interop
- Handles semantic indexing, staging, and storage

## Current State

Version 0.1.0 provides:

- Minimal MAUI shell application
- Placeholder native interop
- No real semantic functionality

Future versions will add:

- File browser and editor views
- Semantic diff visualization
- Staging workflow UI
- Integration with Context-Forge Core APIs

## UI Framework

Context-Forge UI uses Avalonia 11 with `net9.0` (single TFM — no platform suffix). Avalonia renders via Skia on Metal (macOS) and Direct2D (Windows), bypassing UIKit and HWND completely. Window chrome is managed via Avalonia's `ExtendClientAreaToDecorationsHint` API — no ObjC runtime calls, no P/Invoke into AppKit.

The `SimpleTheme` base theme is used rather than `Fluent`. Context-Forge uses a fully custom visual language; SimpleTheme provides correct baseline control templates without imposing Fluent's aesthetic.

### UI Layer (Avalonia)

- **Views**: AXAML-based UI components (`*.axaml`)
- **ViewModels**: Data binding and UI logic
- **Services**: Application-level services (file pickers, dialogs)
- **Assets**: Fonts (TTF), images (SVG), and style resources (AXAML resource dictionaries)

## Non-Goals

- **No web UI**: Desktop-only for now
- **No mobile**: Focus on macOS and Windows desktop
- **No Electron**: Native Avalonia for performance and maintainability

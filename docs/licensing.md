# Context-Forge UI Licensing

## Open-Core Model

Context-Forge UI is licensed under **Apache License 2.0**.

- The UI layer is fully open-source
- Commercial use, modification, and distribution are permitted
- No copyleft restrictions

## Integration with Core

Context-Forge UI depends on Context-Forge Core (also Apache 2.0):

- Both components are open-source
- Proprietary extensions may interact with both UI and Core via public APIs
- Combined distribution is permitted under Apache 2.0

## Proprietary Distributions

Apache 2.0 permits embedding Context-Forge UI in proprietary products:

- Closed-source forks are allowed
- Branding and customization are unrestricted
- Commercial redistribution is permitted

Proprietary distributions must:

- Retain the Apache 2.0 license notice
- Include the NOTICE file
- Comply with Apache 2.0 redistribution terms

## Plugin Extensions

Proprietary UI extensions (e.g., custom views, integrations) may be distributed separately:

- Extensions interact via public APIs or Avalonia extensibility points
- Extensions may be proprietary
- Extensions do not require modification of core UI source

## Brand Assets

The Context-Forge logo and registration mark are reserved.

The following files are **excluded from the Apache 2.0 license** and are © 2026 PlainSight Labs, all rights reserved:

- `src/ContextForge.UI/Resources/appicon.svg`
- `src/ContextForge.UI/Resources/appiconfg.svg`
- `src/ContextForge.UI/Resources/Images/cf_symbol.svg`

These assets may not be used, reproduced, or distributed without explicit written permission from PlainSight Labs, except as required to build and run this software from source in unmodified form.

The full reservation is stated in the `LICENSE` file under "Asset Exception".

## Brand Documentation

The Context-Forge brand guide (`docs/brand-guide.md`) is licensed under:

**Creative Commons Attribution 4.0 International (CC BY 4.0)**

You may share and adapt it provided that proper attribution is given and modifications are clearly indicated. Note that the logo assets described within the brand guide are separately reserved as stated above — the CC BY 4.0 license covers the written documentation only, not the mark itself.

## Third-Party Dependencies

| Package | License | Role |
|---|---|---|
| `Avalonia` 11.3.x | MIT | Core UI framework |
| `Avalonia.Desktop` 11.3.x | MIT | Desktop lifetime (Win/macOS) |
| `Avalonia.Themes.Simple` 11.3.x | MIT | Minimal base control themes |

All Avalonia packages are MIT licensed. MIT is fully compatible with Apache 2.0 for combined distribution.

## Rationale

The open-core Apache 2.0 model:

- Maximizes adoption and ecosystem growth
- Permits commercial applications and value-added products
- Avoids copyleft complexity
- Provides a stable, permissive foundation

## Contribution

Contributions to Context-Forge UI are governed by the Apache 2.0 license.

By contributing, you agree to license your contributions under Apache 2.0.

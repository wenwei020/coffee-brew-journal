# Open Localization & Accessible UI Extension Modules (`extensions/`)

This folder contains the C# extension modules added in **v1.2.0** under the MIT License so blind developers, accessibility engineers, and contributors can inspect, improve, and test how **Coffee Brew Journal (咖啡有记)** handles:

1. **Multi-locale detection & TSV dictionary loading** — [`LocalizationV2.cs`](LocalizationV2.cs)
2. **Artisan Linen theme, accessible GDI+ paint hooks, subtle animations & Arabic RTL support** — [`UiCraft.cs`](UiCraft.cs)

*(Note: Per the project's distribution model, these extension modules, the 16-language dictionaries in [`Lang/`](../Lang/), the Coffee Academy editions in [`Help/`](../Help/), [`Help-EN/`](../Help-EN/), [`Help-I18N/`](../Help-I18N/), the [`Audio/`](../Audio/) spec, and [`installer/`](../installer/) scripts are open under MIT, while core application assemblies remain prebuilt binaries in [Releases](https://github.com/wenwei020/coffee-brew-journal/releases).)*

---

## Module Overview

### `LocalizationV2.cs`
- Detects locale from environment variable `COFFEE_LANG` first, then `CultureInfo.CurrentUICulture`.
- Supports 16 language codes: `zh`, `en`, `ru`, `de`, `fr`, `pt`, `es`, `ja`, `ko`, `el`, `hi`, `vi`, `th`, `ar`, `tr`, `nl`.
- Falls back cleanly to `"en"` when an unsupported system locale is encountered.
- Enables `IsRtl = true` for `"ar"`, routes `ResolveHelpFolder()` to `Help` / `Help-EN` / `Help-I18N\<code>`, and loads `Lang\en.tsv` as a base fallback overlaid by `Lang\<code>.tsv`.

### `UiCraft.cs`
- Defines the Japanese Kissaten / Specialty Coffee Artisan Linen color palette (`CanvasColor`, `SurfaceColor`, `InkColor`, `OliveColor`, `AccentColor`, `BrassColor`, `DialFaceColor`).
- Provides RTL form alignment (`ApplyRtl` sets `RightToLeft = RightToLeft.Yes` while keeping `RightToLeftLayout = false`), header watercolor painting with 3 rising steam wisps, brushed-brass `BrewClock` dial rendering, rounded tactile buttons & stage cards, bookmark tabs, and cubic ease-out `PageTurnAnimation`.

## Mandatory Accessibility & Visual Invariants

If you propose improvements to `LocalizationV2.cs` or `UiCraft.cs`, **never break** any of these invariants:
- **Screen-reader focus & hierarchy untouched:** Never alter control `TabIndex`, `AccessibleName`, `AccessibleDescription`, `AccessibleRole`, or native `Button` / `GroupBox` / `ListBox` / `TabControl` classes.
- **High Contrast compliance:** Whenever `SystemInformation.HighContrast` is true, bypass custom parchment/button/clock owner-drawing and defer to system high-contrast colors.
- **Reduced Motion compliance:** `AnimationsEnabled()` checks `SystemParametersInfo(SPI_GETCLIENTAREAANIMATION = 4162)` and disables animations cleanly when Windows Reduced Motion is active.
- **Silent GUI execution:** Desktop executables must remain compiled with the Windows GUI subsystem (`PE Subsystem = 2`), never spawning console windows.

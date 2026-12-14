# Accessibility Statement & Screen-Reader Design Contract

**Coffee Brew Journal (咖啡有记)** is engineered from the ground up as a **screen-reader-first** desktop application so blind and visually impaired users enjoy full, independent control alongside sighted coffee lovers.

---

## Verified Assistive Technology Support

- **NVDA** (NonVisual Desktop Access) on Windows 10 / Windows 11
- **JAWS** for Windows
- **Windows Narrator**
- **ZDSR (争渡读屏)**
- **Boyi Screen Reader (保益悦听)**

---

## Core Keyboard Navigation Contract

Every primary workflow is 100% keyboard-operable without a mouse:

| Area | Key / Shortcut | Behavior |
| :--- | :--- | :--- |
| Main Window | `Tab` / `Shift + Tab` | Moves sequentially across logically ordered entry fields, brewer parameters, and stage blocks |
| Main Window | `Ctrl + Tab` / `Ctrl + Shift + Tab` | Switches among `Brew Entry`, `History & Manage`, and `Coffee Academy` tabs |
| Main Window | `Esc` | Stops the startup ambient chime cleanly |
| History & Manage | `Space` | Selects / deselects brew records for side-by-side comparison |
| History & Manage | `Enter` | Opens a read-friendly plain-text recipe summary dialog |
| Brew Guide | `Enter` | Opens Brew Timer console and begins stage timing |
| Brew Guide Console | `Esc` / Double `Esc` | Pauses/resumes timer / Cancels brew session cleanly |
| Coffee Academy | `↑` `↓` + `Enter` | Navigates chapters `01`–`23` and opens articles inside WebView2 |

---

## Coffee Academy Accessibility (All 16 Languages)

- **All 23 chapters** are structured semantic HTML5 (`<header>`, `<main>`, `<article>`, `<section>`, `<h1>`–`<h2>`, `<figure>`, `<figcaption>`, `role="note"`).
- **All 40 editorial & diagram illustrations** feature descriptive `<img alt="...">` text translated across **all 16 languages** so screen-reader users hear vivid watercolor artwork descriptions and visual tasting charts.
- **Arabic (`ar`) Right-to-Left Support:** Both desktop forms (`RightToLeft.Yes`, preserving readable layout order with `RightToLeftLayout = false`) and all 23 Arabic Coffee Academy chapters (`<html lang="ar" dir="rtl">`) support RTL reading.

---

## Non-Negotiable Accessibility Invariants for Contributors

When modifying [`extensions/UiCraft.cs`](extensions/UiCraft.cs), [`extensions/LocalizationV2.cs`](extensions/LocalizationV2.cs), [`Lang/`](Lang/), or [`Help-I18N/`](Help-I18N/):

1. **Do NOT replace native accessible WinForms controls** (`Button`, `GroupBox`, `ListBox`, `TabControl`, `TextBox`, `ComboBox`) or remove `AccessibleName`, `AccessibleDescription`, `AccessibleRole`, or `TabIndex`.
2. **Respect Windows High Contrast (`SystemInformation.HighContrast`):** Custom parchment backgrounds, rounded buttons, and analog dial owner-drawing must yield to system High Contrast colors whenever enabled.
3. **Respect Windows Reduced Motion (`SPI_GETCLIENTAREAANIMATION = 4162`):** Decorative animations (such as rising steam wisps or page turns) must automatically disable when system client-area animations are turned off.
4. **Silent GUI Launch (No Console Flash):** Windows executables and launch wrappers must use GUI subsystem (`PE Subsystem = 2`) and never flash cmd/PowerShell console windows that steal screen-reader focus.
5. **Transparent Chinese-Only Voice Notice:** Until native voice packs are added for a language, all non-Chinese editions must continue clearly informing screen-reader users when Spoken Voice Brew Guidance is Chinese-only.

## Report an Accessibility Barrier

If you encounter any unlabeled control, focus trap, broken shortcut, missing `alt` description, or screen-reader conflict, please open an **[Accessibility Issue](https://github.com/wenwei020/coffee-brew-journal/issues/new?template=accessibility-bug.yml)** or email `896595089@qq.com`.

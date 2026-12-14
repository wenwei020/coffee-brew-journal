## Summary

<!-- Describe what this pull request improves for blind/low-vision or sighted Coffee Brew Journal users. -->

## Contribution Area
- [ ] Translation dictionary (`Lang/*.tsv`)
- [ ] Coffee Academy article or `<img alt>` accessibility description (`Help-I18N/` or `Help-EN/`)
- [ ] Voice Brew Guide pack spec / release asset (`Audio/`)
- [ ] Extension module or installer (`extensions/`, `installer/`)
- [ ] Documentation / SEO / AI index (`README.md`, `docs/`, `llms*.txt`)

## Accessibility & Format Checklist
- [ ] Screen-reader `AccessibleName`, `AccessibleDescription`, and `TabIndex` invariants are preserved (see `ACCESSIBILITY.md`).
- [ ] Any UI visual changes respect Windows High Contrast (`SystemInformation.HighContrast`) and Reduced Motion (`AnimationsEnabled()`).
- [ ] For `.tsv` edits: valid UTF-8, exactly 1 tab per non-empty line, `\n` escapes preserved (no raw newlines inside values), `V60&845` kept intact, and Chinese-only Voice Brew Guide notices preserved in non-Chinese editions.
- [ ] For Coffee Academy HTML edits: all `<img alt="...">` descriptions remain present and descriptive; asset paths stay `../../Help-EN/CoffeeAcademy-EN/assets/...`; Arabic chapters preserve `dir="rtl"`.

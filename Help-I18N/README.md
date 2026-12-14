# Coffee Academy Multilingual Editions (`Help-I18N/`)

This folder contains the **14 translated Coffee Academy editions** (`23` HTML articles per language, `322` files total), joining the Chinese original (`../Help/`) and the English edition (`../Help-EN/`) to bring **Coffee Brew Journal (咖啡有记)** to **16 languages worldwide**.

## Language Folders

| Code | Language | Chapters | Notes |
| :--- | :--- | :--- | :--- |
| `ru` | Russian (Русский) | 23 | Cyrillic script |
| `de` | German (Deutsch) | 23 | Specialty coffee terminology |
| `fr` | French (Français) | 23 | Specialty coffee terminology |
| `pt` | Portuguese (Português) | 23 | Specialty coffee terminology |
| `es` | Spanish (Español) | 23 | Specialty coffee terminology |
| `ja` | Japanese (日本語) | 23 | Hand-drip specialty terms |
| `ko` | Korean (한국어) | 23 | Specialty coffee terms |
| `el` | Greek (Ελληνικά) | 23 | Greek script |
| `hi` | Hindi (हिन्दी) | 23 | Devanagari script |
| `vi` | Vietnamese (Tiếng Việt) | 23 | Vietnamese diacritics |
| `th` | Thai (ไทย) | 23 | Thai script |
| `ar` | Arabic (العربية) | 23 | Includes `dir="rtl"` right-to-left reading support |
| `tr` | Turkish (Türkçe) | 23 | Specialty coffee terms |
| `nl` | Dutch (Nederlands) | 23 | Specialty coffee terms |

## Accessibility Rules When Editing Articles

1. **Preserve all 40 `<img alt="...">` descriptions per language:** Every illustration in Coffee Academy carries a detailed `alt` description for screen readers (NVDA, JAWS, Narrator, ZDSR, Boyi). Please refine naturalness without shortening or deleting `alt` text.
2. **Keep asset paths relative:** All translated chapters reference `../../Help-EN/CoffeeAcademy-EN/assets/...` so CSS and watercolor artwork stay shared without duplicating image binaries.
3. **Keep filename numbering (`01 ` .. `23 `):** The built-in reader sorts articles using the two-digit numeric prefix (`01`–`23`). Do not remove the leading chapter number.
4. **Keep `V60&amp;845` intact:** Keep the creator handle `V60&845` (`V60&amp;845` in HTML) unbroken rather than splitting words around `&`.
5. **For Arabic (`ar`):** Keep `<html lang="ar" dir="rtl">` intact.

## 中文说明

本目录包含咖啡学院的 **14 个新增译本**（每个语种 23 篇文章，共 322 篇 HTML），与中文原版（`Help/`）及英文版（`Help-EN/`）共同构成全球 **16 种语言**支持。参与译文润色或无障碍图片标注（每个语种 40 处 `<img alt="...">`）优化时，请保持：
- 每篇文章开头的 `01`～`23` 两位章节编号不变；
- 图片与样式的相对路径 `../../Help-EN/CoffeeAcademy-EN/assets/...` 不变；
- 所有 `<img alt="...">` 无障碍描述完整且自然准确，不删减细节；
- 作者署名 `V60&845`（HTML 中为 `V60&amp;845`）完整不被拆开。

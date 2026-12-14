# Contributing to Coffee Brew Journal (咖啡有记)

Welcome! **Coffee Brew Journal** was created by blind Chinese massage physician **V60&845** so blind, low-vision, and sighted coffee enthusiasts around the world can brew great specialty coffee, learn brewing craft, Dial in recipes, and enjoy every cup independently.

Whether you write code, use a screen reader every day, speak another language, or just love pour-over coffee — **you can make this app better.**

---

## 5 Ways Global Blind & Sighted Contributors Can Help

### 1. Screen Reader & Keyboard Feedback (No Coding Needed!)
Test Coffee Brew Journal with **NVDA**, **JAWS**, **Windows Narrator**, **ZDSR (争渡读屏)**, or **Boyi Screen Reader (保益悦听)**.
- Report missing focus cues, awkward spoken labels, interrupted announcements, or confusing tab order using the **[Accessibility Feedback](.github/ISSUE_TEMPLATE/accessibility-bug.yml)** form.
- See [`ACCESSIBILITY.md`](ACCESSIBILITY.md) for our screen-reader & keyboard design contract.

### 2. Refine Translations & `<img alt>` Accessibility Descriptions (`Lang/` & `Help-I18N/`)
We currently support **16 languages**: `zh`, `en`, `ru`, `de`, `fr`, `pt`, `es`, `ja`, `ko`, `el`, `hi`, `vi`, `th`, `ar` (RTL), `tr`, and `nl`.
- **UI & coffee terminology dictionaries:** [`Lang/*.tsv`](Lang/) (`1,189` tab-separated keys per file).
  - Rules: preserve exact `ChineseKey<TAB>Value` format (one `\t` per line), keep `\n` escapes intact (no raw line breaks inside values), keep leading/trailing spacing on formula fragments, and keep Chinese-only Voice Brew Guide notices honest in non-Chinese editions.
- **Coffee Academy chapters & image descriptions:** [`Help-I18N/`](Help-I18N/) (`23` HTML articles × `14` languages + `40` `<img alt="...">` image descriptions per language).
  - Read [`Help-I18N/README.md`](Help-I18N/README.md) before editing.
- Use the **[Translation Improvement](.github/ISSUE_TEMPLATE/translation-improvement.yml)** issue form or submit a direct Pull Request!

### 3. Contribute Native-Language Voice Brew Guide Packs (`Audio/`)
Currently, spoken step-by-step **Voice Brew Guidance** only ships in **Chinese (`zh-CN-XiaoxiaoNeural`)**.
- Follow [`Audio/VOICE_PACK_GUIDE.md`](Audio/VOICE_PACK_GUIDE.md) and [`Audio/manifest.json`](Audio/manifest.json) to coordinate a native voice pack for English, Japanese, Spanish, German, Arabic, or any other language!

### 4. Share Classic Brewer Profiles, Recipes & Coffee Academy Articles
- Suggest new drippers, variable-flow recipes, coffee origin presets, or Coffee Academy study notes via **[Recipe / Brewer / Academy Idea](.github/ISSUE_TEMPLATE/recipe-and-feature.yml)** or **[GitHub Discussions](https://github.com/wenwei020/coffee-brew-journal/discussions)**.

### 5. Improve Localization Engine, RTL Layout, High Contrast & Installer (`extensions/` & `installer/`)
- Extension modules [`extensions/LocalizationV2.cs`](extensions/LocalizationV2.cs) and [`extensions/UiCraft.cs`](extensions/UiCraft.cs) and installer scripts [`installer/`](installer/) are open under the **MIT License**.
- Every PR touching `extensions/` must respect all screen-reader, High Contrast, Reduced Motion, and GUI silent-launch rules in [`ACCESSIBILITY.md`](ACCESSIBILITY.md).

---

## 欢迎全球视障咖啡爱好者与开发者共同参与优化（中文指南）

**咖啡有记** 由来自中国的盲人按摩医师 **V60&845** 制作，希望让全世界的盲人、低视力朋友与咖啡爱好者都能平等、从容地学习咖啡知识、记录冲煮参数、复现好喝的每一杯。

即使不会写代码，您也可以从以下几个方向帮助本软件变得更好：
1. **读屏与键盘体验反馈**：使用 NVDA、JAWS、Windows 讲述人、争渡读屏、保益悦听测试软件流程，欢迎通过 [无障碍问题反馈模板](.github/ISSUE_TEMPLATE/accessibility-bug.yml) 或 [GitHub Discussions](https://github.com/wenwei020/coffee-brew-journal/discussions) 提交焦点顺序、朗读打断、控件名称等改进建议。
2. **多语言词典与无障碍图片描述润色**：直接校对 [`Lang/`](Lang/) 下的 15 份 `.tsv` 词典，或 [`Help-I18N/`](Help-I18N/) 下 14 个语种的咖啡学院文章与 40 处 `<img alt="...">` 图片描述，让各国精品咖啡术语与盲人看图描述更加地道自然。
3. **各国母语语音陪冲包共建**：参照 [`Audio/VOICE_PACK_GUIDE.md`](Audio/VOICE_PACK_GUIDE.md) 中的 `2,158` 条语音文件清单与节奏规范，发起英语、日语、西班牙语等母语语音向导包录制协作。
4. **本地化与扩展模块优化**：在遵守 [`ACCESSIBILITY.md`](ACCESSIBILITY.md) 读屏焦点、高对比度与减弱动画规范的前提下，提交 [`extensions/`](extensions/) 或 [`installer/`](installer/) 改进。

- Contact Author: **V60&845** (`896595089@qq.com`)

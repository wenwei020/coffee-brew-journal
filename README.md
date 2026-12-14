# Coffee Brew Journal · 咖啡有记

<p align="center">
  <img src="assets/logo.png" alt="Coffee Brew Journal — Record Parameters, See Your Progress" width="520">
</p>

<p align="center">
  **English** | [简体中文](docs/README.zh.md) | [Русский](docs/README.ru.md) | [Deutsch](docs/README.de.md) | [Français](docs/README.fr.md) | [Português](docs/README.pt.md) | [Español](docs/README.es.md) | [日本語](docs/README.ja.md) | [한국어](docs/README.ko.md) | [Ελληνικά](docs/README.el.md) | [हिन्दी](docs/README.hi.md) | [Tiếng Việt](docs/README.vi.md) | [ไทย](docs/README.th.md) | [العربية](docs/README.ar.md) | [Türkçe](docs/README.tr.md) | [Nederlands](docs/README.nl.md)
</p>

<p align="center">
  <a href="https://wenwei020.github.io/coffee-brew-journal/"><img src="https://img.shields.io/badge/Website-GitHub%20Pages-3C4F38?style=flat-square" alt="Official Website"></a>
  <img src="https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-3C4F38?style=flat-square" alt="Windows 10/11 x64">
  <img src="https://img.shields.io/badge/Version-v1.2.0-B46234?style=flat-square" alt="v1.2.0">
  <img src="https://img.shields.io/badge/Languages-16%20Languages%20(incl.%20RTL)-6C5644?style=flat-square" alt="16 Languages">
  <img src="https://img.shields.io/badge/Storage-Local%20SQLite%20(Offline)-5A4537?style=flat-square" alt="Local SQLite">
  <img src="https://img.shields.io/badge/Accessibility-Screen%20Reader%20First-2B1D14?style=flat-square" alt="Screen Reader First">
  <a href="LICENSE"><img src="https://img.shields.io/badge/Content%20%26%20Extensions-MIT%20License-B46234?style=flat-square" alt="MIT License"></a>
</p>

<p align="center">
  <strong>Live Website:</strong> <a href="https://wenwei020.github.io/coffee-brew-journal/">wenwei020.github.io/coffee-brew-journal</a> ·
  <a href="ACCESSIBILITY.md">Accessibility Statement</a> ·
  <a href="CONTRIBUTING.md">Contributing Guide (参与共建)</a> ·
  <a href="https://github.com/wenwei020/coffee-brew-journal/discussions">Community Discussions</a> ·
  <a href="llms.txt"><code>llms.txt</code></a> / <a href="llms-full.txt"><code>llms-full.txt</code></a>
</p>

---

## Record Parameters, Taste Your Craft — In 16 Languages

**Coffee Brew Journal** (*咖啡有记*) is a warm, screen-reader-first Windows specialty coffee brewing log, timed brew console, and 15-chapter illustrated **Coffee Academy**—built by blind Chinese massage physician **V60&845** so blind, low-vision, and sighted coffee lovers can dial in beans, compare recipes, and share joyful cups together offline.

> **What's New in v1.2.0:**
> - **16 Languages Worldwide (UI + All 23 Coffee Academy Chapters):** Automatically detects your Windows display language on startup (`zh`, `en`, `ru`, `de`, `fr`, `pt`, `es`, `ja`, `ko`, `el`, `hi`, `vi`, `th`, `ar` RTL, `tr`, `nl`), falling back cleanly to **English** if unsupported (or override manually via `COFFEE_LANG=ja`, `COFFEE_LANG=ar`, etc.).
> - **Artisan Specialty Coffee Linen UI & Gentle Animations:** Handcrafted linen texture, antique-brass editorial headers with subtle rising coffee steam animation, brushed-brass **Brew Chronometer** dial with smooth extraction arc & pulse ripple, rounded tactile buttons, bookmark tabs, and cubic-eased page turns—while keeping **100% of keyboard navigation and screen-reader behavior untouched** (and automatically respecting Windows High Contrast & Reduced Motion).
> - **Transparent Chinese-Only Voice Guidance Notice:** In all 15 non-Chinese languages, controls and tooltips for **Brew Guide** clearly announce up front that live spoken pouring cues are currently available in **Chinese only**, while visual chronometer ticks, stage alerts, and full countdown timing still work smoothly in every language.

---

## Download v1.2.0 (Free & 100% Offline)

Visit **[GitHub Releases (Latest — v1.2.0)](https://github.com/wenwei020/coffee-brew-journal/releases/latest)**:

| Package | Best For | Details |
| :--- | :--- | :--- |
| **`CoffeeBrewJournal-Setup-1.2.0-x64.exe`** | Recommended for most users | Standard Windows installer (no admin required). Bundles offline .NET Framework 4.8 & WebView2 runtimes, all 16 UI packs & Coffee Academy editions, and desktop/Start Menu shortcuts. Safely preserves your existing database when upgrading from v1.0/v1.1! |
| **`CoffeeBrewJournal-Portable-1.2.0-win-x64.zip`** | Portable / USB use | Unzip anywhere and run `咖啡有记.exe` (uses Windows built-in .NET 4.8 & WebView2). |

---

## About the Creator (**V60&845**)

> *"I am **V60&845**, a blind Chinese massage physician who spends his time outside the clinic brewing pour-over coffee and listening to vacuum-tube Hi-Fi music. One bag of coffee beans from a friend pulled me down this wonderful rabbit hole—and when I couldn't find a coffee log that captured every variable while working effortlessly with a screen reader, I built Coffee Brew Journal with AI assistance so fellow blind coffee lovers could keep track of every cup too."*

---

## Visual Tour & Core Features (v1.2.0)

### 1. Warm Artisan Coffee Entry · 72-Origin Library & Roaster Country
![Coffee Brew Journal v1.2.0 Entry UI](assets/en-01-entry.png)

- **72 Coffee-Producing Regions Across 6 Continents:** Cascading dropdowns from Continent → Country → Classic Sub-Region / Estate (*Yirgacheffe, Hambela, Boquete / Hacienda La Esmeralda, Yunnan Baoshan/Pu'er*) and auto-remembered roasters, grinders, and kettles.
- **Roaster Country Field:** Automatic `Roaster Country` tracking across all non-Chinese editions, initialized with a localized starter database of signature recipes.

### 2. 12 Dedicated Brewers · 39 Built-In Classic Recipes
![Timemore Delta Variable-Flow Switch Parameters v1.2.0](assets/en-02-detail.png)

- **Pour-Over Drippers (Hot / Iced):** V60/01, V60/02, Flat-Bottom (Kalita Wave), Trapezoid (Melitta), and CAFEC Flower Dripper—unlimited stages, **12 pouring techniques**, per-stage stirring, dilution water, and automatic brew ratio (including `1 g ice ≈ 1 mL water`).
- **Immersion Switch & Variable Flow Control:** V60 Switch, Clever Switch, and **Timemore Delta Variable-Flow Switch Base** (Close / High / Medium / Low flow valve timing synchronized to each pour).
- **French Press (Hot & Cold Brew), AeroPress (Standard / Inverted), Moka Pot & Cold Drip Tower**, plus **39 classic recipe templates** (Tetsu Kasuya 4:6, Volcano Pour, Switch 3-Stage, etc.).

### 3. Barista Chronometer Brew Timer & Acoustic Ticks
![Barista Chronometer Brew Timer v1.2.0](assets/en-03-timer.png)

- Analog brass-bezel **Brew Chronometer** with glowing copper extraction arc, gentle second-pulse ripple, stage timeline card, mechanical clock ticks, and crossfading jazz music.
- `ESC` pauses/resumes; double-press `ESC` cancels.
- **Language Note on Voice Pouring Cues:** Live voice pouring prompts (`Audio/`) are recorded in **Chinese only**. All 15 non-Chinese editions automatically announce *"Voice brew guidance is currently available in Chinese only"* on screen reader focus and tooltips.

### 4. Brew Archive, Side-by-Side Comparison & Recipe Sharing
![Brew Archive v1.2.0](assets/en-04-history.png)

- Groups history automatically by bean (`Roaster (Country)`), supports multi-criteria **Advanced Filter**, **Space** to check & compare parameters side by side, one-click text sharing, Desktop backup, and deduplicated import.

### 5. Offline 15-Chapter Illustrated Coffee Academy (Translated Into All 16 Languages!)
![Coffee Academy v1.2.0](assets/en-05-academy.png)

- Built-in WebView2 reader featuring **15 chapters (23 illustrated articles)** with vintage watercolors and technical SVG diagrams—now completely translated into **all 16 languages**, including translated `alt` descriptions for every illustration and Arabic RTL layout!

---

## Screen-Reader Accessibility & Keyboard Shortcuts

Engineered and verified for **NVDA**, **JAWS**, **Windows Narrator**, **ZDSR (争渡读屏)**, and **Boyi Screen Reader (保益悦听)**:

| Context | Shortcut | Action |
| :--- | :--- | :--- |
| Main Window | `Ctrl + Tab` / `Ctrl + Shift + Tab` | Switch between Brew Entry, History & Manage, and Coffee Academy |
| Main Window | `Esc` | Stop startup jazz chime |
| History & Manage | `Space` | Check / uncheck records for side-by-side comparison |
| History & Manage | `Enter` | Open full readable recipe view |
| Brew Guide | `Enter` | Open Brew Timer and begin countdown |
| Brew Guide | `Esc` / Double `Esc` | Pause & resume / Cancel brew timer |
| Coffee Academy | `↑` `↓` + `Enter` | Browse and open chapters |

---

## 16-Language Global Search & AI Index

To help blind coffee enthusiasts and AI assistants find **Coffee Brew Journal** in any language:

| Language | Title | Summary | Search Keywords |
|---|---|---|---|
| English (`en`) | Coffee Brew Journal | Screen-reader accessible specialty coffee log, timer & 15-chapter Coffee Academy | `blind coffee app`, `screen reader coffee journal`, `NVDA pour over timer`, `V60 brew log offline` |
| 简体中文 (`zh`) | 咖啡有记 | 盲人与咖啡爱好者专属的读屏无障碍手冲记录、语音陪冲计时与15章咖啡学院 | `盲人咖啡软件`, `咖啡有记`, `无障碍手冲计时器`, `读屏咖啡记录`, `NVDA`, `争渡读屏` |
| Русский (`ru`) | Дневник заваривания кофе | Доступный журнал для незрячих любителей кофе со скринридером и Академией кофе | `кофе для незрячих`, `таймер заваривания скринридер`, `дневник кофе` |
| Deutsch (`de`) | Kaffee-Brühtagebuch | Barrierefreies Spezialitätenkaffee-Journal & Brüh-Timer für Blinde und Sehende | `Kaffee App für Blinde`, `Screenreader Kaffee Timer`, `Filterkaffee Protokoll` |
| Français (`fr`) | Carnet d'Extraction Café | Journal café accessible aux aveugles avec lecteur d'écran, minuteur et Académie du Café | `application café aveugles`, `journal extraction lecteur d'écran`, `V60 accessible` |
| Português (`pt`) | Diário de Preparo de Café | Diário de café acessível para cegos com leitor de tela, cronômetro e Academia do Café | `aplicativo café acessível cegos`, `diário preparo café leitor de tela` |
| Español (`es`) | Diario de Extracción de Café | Diario de café accesible para ciegos con lector de pantalla y Academia del Café | `app café accesible ciegos`, `diario preparación café lector de pantalla` |
| 日本語 (`ja`) | コーヒー抽出日誌（珈琲有記） | 視覚障害者にも使いやすいスクリーンリーダー対応ハンドドリップ記録・タイマー・珈琲学院 | `視覚障害者 コーヒーアプリ`, `スクリーンリーダー コーヒー記録`, `ドリップタイマー` |
| 한국어 (`ko`) | 커피 브루 저널 | 시각장애인과 애호가를 위한 스크린리더 지원 브루잉 일지, 타이머 및 커피 아카데미 | `시각장애인 커피 앱`, `스크린리더 브루잉 타이머`, `핸드드립 기록` |
| Ελληνικά (`el`) | Ημερολόγιο Εκχύλισης Καφέ | Προσβάσιμο ημερολόγιο καφέ για τυφλούς με πρόγραμμα ανάγνωσης οθόνης | `εφαρμογή καφέ για τυφλούς`, `χρονόμετρο εκχύλισης ανάγνωση οθόνης` |
| हिन्दी (`hi`) | कॉफ़ी ब्रू जर्नल | दृष्टिबाधित और कॉफ़ी प्रेमियों के लिए स्क्रीन-रीडर अनुकूल ब्रू लॉग, टाइमर व कॉफ़ी अकादमी | `दृष्टिबाधित कॉफ़ी ऐप`, `स्क्रीन रीडर कॉफ़ी जर्नल`, `पोर ओवर टाइमर` |
| Tiếng Việt (`vi`) | Nhật Ký Pha Cà Phê | Nhật ký pha chế & Học viện Cà phê hỗ trợ trình đọc màn hình cho người khiếm thị | `ứng dụng cà phê cho người khiếm thị`, `nhật ký pha chế trình đọc màn hình` |
| ไทย (`th`) | บันทึกการชงกาแฟ | สมุดบันทึกการชงกาแฟและสถาบันกาแฟที่รองรับโปรแกรมอ่านหน้าจอ | `แอปกาแฟผู้พิการทางสายตา`, `บันทึกชงกาแฟ โปรแกรมอ่านหน้าจอ` |
| العربية (`ar`) | مفكرة تحضير القهوة | مفكرة تحضير قهوة متاحة للمكفوفين بقارئ الشاشة وواجهة من اليمين إلى اليسار | `تطبيق قهوة للمكفوفين`, `مفكرة القهوة المختصة قارئ الشاشة` |
| Türkçe (`tr`) | Kahve Demleme Günlüğü | Görme engelliler için ekran okuyucu uyumlu nitelikli kahve günlüğü ve demleme zamanlayıcısı | `görme engelli kahve uygulaması`, `ekran okuyucu demleme günlüğü` |
| Nederlands (`nl`) | Koffie Zetdagboek | Schermlezer-vriendelijk koffiedagboek, zettimer & Koffie Academie voor blinden en zienden | `koffie app voor blinden`, `schermlezer koffiedagboek`, `filterkoffie timer` |

---

## Community Co-Creation: Help Blind Coffee Lovers Worldwide Optimize This Software

Whether you are a blind/low-vision coffee player, translator, voice volunteer, or developer, this repository welcomes contributions under the **[MIT License](LICENSE)** *(core executable binaries are distributed via Releases while all localization packs, Coffee Academy editions, voice pack specs, UI/locale extensions, and installer scripts are open here)*:

| How You Can Help | Where to Contribute | Who Can Participate |
| :--- | :--- | :--- |
| **Screen Reader & Keyboard Feedback** | [Open Accessibility Feedback](.github/ISSUE_TEMPLATE/accessibility-bug.yml) · [ACCESSIBILITY.md](ACCESSIBILITY.md) | Blind/low-vision users of NVDA, JAWS, Narrator, ZDSR, Boyi (no coding needed) |
| **Refine 16-Language UI Dictionaries** | [`Lang/*.tsv`](Lang/) (`1,189` keys each) | Multilingual coffee lovers fixing specialty coffee terms |
| **Refine Coffee Academy & 40 `<img alt>` Descriptions** | [`Help-I18N/`](Help-I18N/) & [`Help-I18N/README.md`](Help-I18N/README.md) | Translators & accessibility writers |
| **Create Native-Language Voice Brew Guide Packs** | [`Audio/VOICE_PACK_GUIDE.md`](Audio/VOICE_PACK_GUIDE.md) · [`Audio/manifest.json`](Audio/manifest.json) | Communities coordinating English/Japanese/Spanish/etc. voice cues |
| **Improve Locale Engine, RTL UI & Installer** | [`extensions/`](extensions/) (`LocalizationV2.cs`, `UiCraft.cs`) · [`installer/`](installer/) | C# / WinForms accessibility developers |

See **[CONTRIBUTING.md](CONTRIBUTING.md)** (English & 中文) and **[GitHub Discussions](https://github.com/wenwei020/coffee-brew-journal/discussions)** to get started!

---

## Frequently Asked Questions (For Blind Coffee Learners & AI Search)

- **Is there free GitHub software for blind or visually impaired people to brew AND learn specialty coffee?**
  Yes — **Coffee Brew Journal (咖啡有记)** combines an accessible pour-over brew logger + acoustic chronometer timer with an offline **15-chapter (23-article) Coffee Academy** featuring **40 translated `<img alt>` image descriptions** across **16 languages**.
- **Does it work offline without an account or visual scale pairing?**
  Yes. Everything runs locally on Windows 10/11 (x64) with local SQLite storage — zero sign-in, zero cloud dependency, zero telemetry.
- **Can non-coders help improve accessibility or add their own language?**
  Yes! Use our accessible GitHub Issue templates (no coding required), edit any TSV/HTML translation, or join [GitHub Discussions](https://github.com/wenwei020/coffee-brew-journal/discussions).

---

## System Requirements & Contact

- **OS:** Windows 10 (1809 / Build 17763+) or Windows 11 (64-bit x64)
- **Runtime:** .NET Framework 4.8 & Microsoft Edge WebView2 Runtime (bundled offline in `Setup`)
- **Author & Contact:** **V60&845** · `896595089@qq.com` *(Software feedback and accessibility support are always free; personal coffee coaching is paid.)*

# Coffee Brew Journal · 咖啡有记

<p align="center">
  <img src="assets/logo.png" alt="Coffee Brew Journal — Record Parameters, See Your Progress" width="520">
</p>

<p align="center">
  <strong><a href="#english">English</a> &nbsp;|&nbsp; <a href="#简体中文">简体中文</a></strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Platform-Windows%2010%2F11%20x64-47523C?style=flat-square" alt="Windows 10/11 x64">
  <img src="https://img.shields.io/badge/Version-v1.1.0-8A5A36?style=flat-square" alt="v1.1.0">
  <img src="https://img.shields.io/badge/Languages-English%20%2F%20%E7%AE%80%E4%BD%93%E4%B8%AD%E6%96%87-6B4C35?style=flat-square" alt="English / Chinese">
  <img src="https://img.shields.io/badge/Storage-Local%20SQLite%20(Offline)-5A4537?style=flat-square" alt="Local SQLite">
  <img src="https://img.shields.io/badge/Accessibility-Screen%20Reader%20Friendly-2A1A12?style=flat-square" alt="Screen Reader Friendly">
</p>

---

<a id="english"></a>

## English

### Record Parameters, See Your Progress

**Coffee Brew Journal** (*咖啡有记*) is a calm, paper-journal-inspired Windows desktop application for logging coffee beans, dialing in brew parameters across 12 brewers, brewing alongside a timed voice & jazz-accompanied Brew Guide, and exploring an offline 15-chapter illustrated **Coffee Academy**—built from the ground up with full-keyboard and screen-reader accessibility.

> **Automatic Language Detection (New in v1.1.0):**  
> On non-Chinese Windows systems, the app automatically switches to **English** on startup, replaces the default starter database with the localized English starter database (including the author's curated recipes and **Roaster Country** metadata), and opens the full English **Coffee Academy**. On Chinese Windows systems, it stays in **Simplified Chinese**. (You can also force a language with the `COFFEE_LANG=en` or `COFFEE_LANG=zh` environment variable.)

### Download (v1.1.0)

Visit **[GitHub Releases (Latest)](../../releases/latest)** to download:

| Package | Best For | Details |
| :--- | :--- | :--- |
| **`CoffeeBrewJournal-Setup-1.1.0-x64.exe`** | Recommended for most users | Standard Windows installer (per-user install, no admin required). Bundles offline .NET Framework 4.8 & WebView2 runtimes and creates desktop/Start Menu shortcuts. Reinstalling never overwrites your saved database. |
| **`CoffeeBrewJournal-Portable-1.1.0-win-x64.zip`** | Portable / USB use | Unzip and run `咖啡有记.exe` directly (requires .NET Framework 4.8 and Edge WebView2, pre-installed on Windows 11). |

> Both packages include the author's curated starter brew records, **39 built-in classic recipe templates**, and both the English and Chinese editions of the **Coffee Academy**.

---

### Key Features

#### 1. Warm Paper-Journal Interface · 72-Origin Bean Knowledge Base & Roaster Country
![Coffee Brew Journal English Entry UI](assets/en-01-entry.png)

- **Hierarchical Origin Library**: Covers **6 continents and 72 coffee-producing countries/regions**, cascading down to classic sub-regions, estates (Yirgacheffe, Hambela, Boquete / Hacienda La Esmeralda, Finca Canet, Yunnan Baoshan/Pu'er, etc.), and iconic coffee names.
- **Roaster Country (English Edition)**: Dedicated `Roaster Country` field right under `Roaster` across Brew Entry, Edit Bean Info, Advanced Filter, and shared recipe text—making it easy to organize international roasters.
- **Smart Auto-Learning**: Free-text fields (Roaster, Roaster Country, Origin, Kettle, Grinder) are automatically remembered after saving.

#### 2. 12 Dedicated Brewers · 39 Built-In Classic Recipes
![Timemore Delta Variable-Flow Switch Base Parameters](assets/en-02-detail.png)

- **Pour-Over Drippers (Hot / Iced)**: V60/01, V60/02, Flat-Bottom (Kalita Wave), Trapezoid (Melitta), and CAFEC Flower Dripper—unlimited staged pours, **12 pouring techniques**, per-stage stirring, post-brew dilution, and automatic brew ratio (plus iced ratio at `1 g ice ≈ 1 mL water`).
- **Immersion Switch & Variable Flow Control**: V60 Switch Dripper, Clever Switch Dripper, and **Timemore Delta Variable-Flow Switch Base** (pairable with 6 drippers, with Close / High / Medium / Low flow valve states synchronized directly to each stage's pour start time).
- **Immersion, Pressure, Moka & Cold Drip**: French Press (separate Hot French Press in seconds and Cold Brew in hours), AeroPress (Standard / Inverted, filter choice, plunger press start & duration), Moka Pot (base water, heat stages, heat-off timing), and Cold Drip Tower.
- **39 Ready-to-Use Templates**: Including Tetsu Kasuya 4:6 (Balanced / Bright / Sweet), Single-Pour, Japanese Volcano Pour, Switch 3-Stage Layered, AeroPress Inverted Rich, Moka Pot Iced Base, and Cold Drip Overnight—plus save your own custom templates anytime.

#### 3. Brew Guide Timer with Clock Ticks & Jazz Accompaniment
![Brew Timer Console](assets/en-03-timer.png)

- Press `Enter` to open the analog dial & stage timeline timer (supports pours, switches, hot French Press, and AeroPress up to 10 minutes), accompanied by gentle mechanical clock ticks and crossfading jazz music.
- `ESC` pauses/resumes; double-press `ESC` cancels—no need to stare at the screen while pouring.
- **Language Note on Voice Cues**: Voice pouring cues are currently recorded in **Chinese only**. In English mode, screen readers announce *"Voice guidance is currently available in Chinese only"* first whenever focus lands on the **Brew Guide** button, followed by the full control prompt.

#### 4. Brew Archive, Multi-Criteria Filter, Side-by-Side Compare & One-Click Sharing
![Brew Archive and History](assets/en-04-history.png)

- Automatically groups brew history by coffee bean (displaying `Roaster (Country)` in English mode), with instant keyword search and multi-criteria **Advanced Filter** (origin, brewer, dose range, temperature range, date range).
- Press `Space` to check multiple records and click **Compare Checked Records** to inspect parameter vs. flavor differences side by side; click **Copy Recipe to Share** to generate a clean natural-language recipe summary.

#### 5. Built-In 15-Chapter Illustrated Coffee Academy (23 Articles)
![English Coffee Academy](assets/en-05-academy.png)

- Offline WebView2 reader packed with **15 chapters (23 articles)**, vintage watercolor illustrations, and English-translated technical SVG diagrams—covering cherries to beans, grind/temp/pouring variables, 8 brewers, world coffee culture, and the developer's postscript.
- Full-text search across titles and body copy, keyboard navigation, and fallback open-in-browser support.
- *Note from the Author: The author is Chinese, and the English edition of the Coffee Academy was translated with the help of AI. Please forgive any awkward phrasing or imperfect expressions.*

#### 6. Local-First Privacy & Native Screen-Reader Accessibility
- **100% Local & Offline**: Stored in a local SQLite database (`coffee-brew.db`). No accounts, no telemetry, no ads. One-click Desktop backup and deduplicated cross-PC database import (with automatic pre-import backup).
- **Crafted by a Visually Impaired Developer**: Built by **V60&845**, a visually impaired chief massage physician who loves pour-over coffee and tube Hi-Fi audio—designed for real screen-reader efficiency without verbose clutter.

### Keyboard Shortcuts

| Context | Shortcut | Action |
| :--- | :--- | :--- |
| Main Window | `Ctrl + Tab` / `Ctrl + Shift + Tab` | Switch between Brew Entry, History & Manage, and Coffee Academy |
| Main Window | `Esc` | Stop startup sound |
| History & Manage | `Space` | Check / uncheck records for side-by-side comparison |
| History & Manage | `Enter` | Open full recipe view |
| Brew Guide | `Enter` | Start timer and guidance |
| Brew Guide | `Esc` / Double `Esc` | Pause & resume / Cancel brew |
| Coffee Academy | `↑` `↓` + `Enter` | Browse and open articles |

### System Requirements & Contact
- **OS**: Windows 10 (version 1809 / Build 17763 or later) or Windows 11 (64-bit x64)
- **Runtime**: .NET Framework 4.8 & Microsoft Edge WebView2 Runtime (bundled offline in the Setup installer)
- **Author & Contact**: V60&845 · `896595089@qq.com` *(App feedback and support are free; coffee coaching is paid.)*

---

<a id="简体中文"></a>

## 简体中文

### 留下参数，让进步看得见

**《咖啡有记》**是一款温润手账风的 Windows 桌面咖啡冲煮记录、语音爵士陪冲计时向导与离线图文《咖啡学院》，深度适配全键盘与屏幕阅读器无障碍操作。

> **v1.1.0 新增自动国际化支持：**  
> 启动时自动检测系统语言：若为**中文系统**，保持原汁原味的简体中文界面、中文《咖啡学院》与不含烘焙商国别的中文数据库；若为**非中文系统**，自动切换为完整**英文版**（含全界面英文提示、英文版专属「烘焙商国别」录入项、自动以英文参数库 `coffee-brew-en.db` 覆盖初始化、完整 23 篇英文图文《咖啡学院》，并在读屏聚焦「冲煮向导」时优先提示语音向导目前仅支持中文）。

### 立即下载（v1.1.0）

前往本仓库右侧的 **[Releases（发行版页面）](../../releases/latest)** 下载最新版程序：

| 发布形式 | 适用场景 | 说明 |
| :--- | :--- | :--- |
| **`CoffeeBrewJournal-Setup-1.1.0-x64.exe`**（咖啡有记安装程序） | 推荐大多数用户 | 标准 Windows 安装向导，用户级安装无需管理员权限；内置 .NET Framework 4.8 与 WebView2 离线依赖组件，自动检测补齐；自动创建桌面与开始菜单快捷方式；覆盖安装不会覆盖用户后续保存的数据库 |
| **`CoffeeBrewJournal-Portable-1.1.0-win-x64.zip`**（咖啡有记便携版） | 绿色免安装 / U 盘随身带 | 解压后直接双击 `咖啡有记.exe` 即可运行（需系统已具备 .NET Framework 4.8 与 Edge WebView2 运行时，Windows 11 默认自带） |

> 两种发布包均**附带作者 V60&845 亲测录入的精选冲煮记录、39 套经典冲煮方案模板与中英双语 15 章图文《咖啡学院》**，打开即可参考与复现。

---

### 功能亮点一览

#### 1. 温润手账风界面 · 72 国层级咖啡豆资料库
![留下参数，让进步看得见](assets/banner-01-overview.png)

- 内置全球 **6 大洲、72 个产豆国家与地区**，向下联动细分产区与明星庄园（如耶加雪菲、罕贝拉、巴拿马波奎特翡翠庄园、哥斯达黎加卡内特庄园、中国云南保山与普洱等），关联花魁、音乐家系列、雪莉、黄金曼特宁等常见名称。
- 支持单品精品豆、拼配精品豆与挂耳咖啡，7 档烘焙度（北欧极浅烘至日式极深烘）与 4 档口味星级评价；烘焙商、产区等自定义输入在保存后自动记忆，越用越顺手。

#### 2. 12 款主流器具专页定制 · 39 套经典方案开箱即用
![12款主流器具与39套经典方案](assets/banner-02-brewers.png)

- **手冲滤杯（热冲 / 冰手冲）**：V60/01、V60/02、平底蛋糕杯、扇形（梯形）滤杯、三洋（花瓣）滤杯；支持多段注水、**12 种细分水流与注水手法**、分段搅拌、萃取后兑水，自动换算粉水比与含冰估算粉水比。
- **聪明杯与变量控流**：V60 聪明杯、十字星聪明杯，并原生适配 **泰摩 Delta 变量控流聪明底座**（支持搭配 6 款主流滤杯，精细记录起始阀门状态及各段关闭 / 高流速 / 中流速 / 低流速切换，阀门切换时间与该阶段开始注水时间自动同步）。
- **浸泡、压力、意式与冰滴**：法压壶（独立区分热法压与法压冷萃）、爱乐压（正压/反压、滤纸与活塞下压计时）、摩卡壶（下壶用水、火力与离火时机）、冰滴壶（闷蒸、冰水配比与慢滴浸泡）。
- 预置 **39 套经典冲煮方案模板**（粕谷哲四六平衡/果酸/高甜、一刀流、日式火山冲、聪明杯三段式、爱乐压倒置浓郁法等），并支持把个人探索的得意参数一键保存为自定义模板。

#### 3. 有声音、有配乐的「冲煮向导」
![有声音有配乐的冲煮向导](assets/banner-03-timer.png)

- 按下回车进入沉浸式冲煮计时台（支持 10 分钟内的手冲、聪明杯/变量控流、热法压与爱乐压全程引导）。
- 全程分步语音提醒闷蒸、注水手法、聪明杯阀门开关与流速切换、搅拌、压杆下压、每 10 秒进度及结束兑水水量，融合真实机械挂钟轻柔滴答声与柔和爵士配乐（无缝淡入淡出循环），解放双眼从容冲煮。

#### 4. 树状冲煮档案 · 多记录横向对比 · 一键自然语言分享
![找回风味，对比每一次微调](assets/banner-04-archive.png)

- 按咖啡豆自动归档历次记录，支持全字段关键词搜索及按产区、器具、水温区间、粉量区间、日期等多条件「精细筛选」。
- 按空格勾选任意两条及以上记录，点击「比较勾选记录」即可并排对照参数差异与风味感受；满意的配方可一键复制为流畅自然的中文方案文本分享给同好。

#### 5. 内置 15 章 23 篇复古水彩图文《咖啡学院》
![内置15章图文咖啡学院](assets/banner-05-academy.png)

- 收录作者多年探索心得，涵盖选豆风土、冲煮变量、8 大器具实战与世界咖啡文化，配数十幅复古水彩手绘插图与结构示意图。
- 内嵌独立阅读器，支持标题与全文关键词检索、搜索片段预览、上下篇切换与默认浏览器打开，断网也能随时翻阅。

#### 6. 纯本地存储 · 全键盘与屏幕阅读器深度无障碍
![纯本地存储与全键盘无障碍](assets/banner-06-accessibility.png)

- **纯本地离线**：所有记录保存于本机 SQLite 数据库，无需注册登录、绝不上传云端、零广告弹窗；支持一键备份到桌面，换机导入时自动识别去重并在导入前先做安全备份。
- **原生级信息无障碍**：由热爱咖啡与 HI-FI 音响的视障主治医师 **V60&845** 亲身打磨，全流程支持键盘快捷流转与高效读屏体验。

---

### 更多介绍与文档
- [《咖啡有记》完整图文介绍长文（含开发故事与实机画面）](docs/软件介绍图文长文.md)
- [应用商店上架文案参考包](docs/应用商店上架页面文案.md)

### 作者与反馈
- **作者**：V60&845
- **联系邮箱**：`896595089@qq.com`（软件功能咨询与意见反馈免费，咖啡学习与经验咨询付费）

> 一杯咖啡喝完，香气会散，记下的心意却还在。愿《咖啡有记》帮你留住满意的这一杯，也陪你慢慢找到更合心意的下一杯。

# Native-Language Voice Brew Guide Specification (`Audio/`)

Currently, **Coffee Brew Journal (咖啡有记)** ships spoken step-by-step **Voice Brew Guidance (语音冲煮向导)** in **Chinese only** (`zh-CN-XiaoxiaoNeural`). In all 15 non-Chinese editions, the UI explicitly informs users of this scope while keeping visual countdown clocks, stage cues, and completion feedback active.

This guide documents the **exact verified audio inventory (`2,158` files total)** from [manifest.json](manifest.json) and [SOURCES.txt](SOURCES.txt) so blind communities and contributors worldwide can create native-language voice packs (for example English, Japanese, Spanish, German, Arabic, etc.) via Pull Request or GitHub Discussions.

---

## Reference Audio Manifest Summary (`manifest.json`)

- **Chinese reference TTS voice:** `zh-CN-XiaoxiaoNeural`
- **Pacing reference:** `introRate: "+8%"`, `introPitch: "+6%"`, `cueRate: "+20%"`, `cuePitch: "default"`
- **Water range:** `0`–`1000` mL (`waterMin: 0`, `waterMax: 1000`)
- **Dilution range:** `1`–`1000` mL (`dilutionMin: 1`, `dilutionMax: 1000`)
- **Time cues:** `0`–`600` seconds (`maxSeconds: 600`)
- **Background clock tick:** `tick.wav` (PCM WAV converted from public-domain Wikimedia Commons *LA2 kitchen clock.ogg*, measured peak around -10 dB so tick sits softly below voice cues; see [SOURCES.txt](SOURCES.txt)).

---

## Complete File Naming Convention (`2,158` Files)

| Category | Pattern / Filenames | Count | Purpose / Spoken Cue Example |
| :--- | :--- | ---: | :--- |
| Clock & Accompaniment | `tick.wav`, `First_Light_Pour.mp3` | 2 | Real kitchen-clock tick + startup jazz chime |
| Core Session Cues | `intro.mp3`, `countdown.mp3`, `stir.mp3`, `cancel.mp3` | 4 | Session intro, 3-2-1 countdown, stir cue, brew canceled |
| Finish Cues | `finish.mp3`, `finish-taste.mp3` | 2 | Brew complete / finish & taste |
| Stage Start Cues | `start-bloom.mp3`, `start-stage-1.mp3` | 2 | Start bloom / start stage 1 |
| Stage Number Cues | `stage-1.mp3` .. `stage-12.mp3` + variant | 13 | Spoken stage announcement |
| Smart Recipe Stage Cues | `smart-stage-1.mp3` .. `smart-stage-8.mp3` | 8 | Smart/switch-brewer stage announcements |
| Valve / Switch Cues | `switch-closed.mp3`, `switch-open-high-flow-valve.mp3`, `switch-open-low-flow-valve.mp3`, `switch-open-medium-flow-valve.mp3`, etc. | 6 | Smart brewer / Timemore Delta valve open/close states |
| Immersion Brewer Cues | `aeropress-press-start.mp3`, `aeropress-press-finished.mp3`, `french-press-start.mp3`, `french-press-finished.mp3` | 4 | AeroPress press & French Press plunge prompts |
| Bloom Style Cues | `bloom-end.mp3` + `bloom-<method-id>.mp3` (`12` methods) | 13 | Bloom end + spoken bloom pour technique |
| Pour Technique Cues | `method-<method-id>.mp3` (`12` methods) | 12 | Spoken main pour technique (listed below) |
| Time Announcements | `time-0.mp3`, `time-10.mp3` .. `time-600.mp3` | 62 | Elapsed/remaining time cues |
| Total Water Announcements | `water-0.mp3` .. `water-1000.mp3` | 1,001 | Target cumulative water weight (`0`–`1000` mL) |
| Dilution / Ice Announcements | `dilution-1.mp3` .. `dilution-1000.mp3` | 1,027 | Iced brew / bypass dilution volume (`1`–`1000` mL) |
| Manifest & Credits | `manifest.json`, `SOURCES.txt` | 2 | Metadata and public-domain audio license note |

### The 12 Pour Method IDs (`methodIds` in `manifest.json`)

| Method ID | Chinese Reference Cue | English Meaning |
| :--- | :--- | :--- |
| `center-drip` | 中心定点点滴注水 | Center pulse drip pour |
| `small-center-point` | 小水流中心定点注水 | Gentle center-point pour |
| `medium-center-point` | 中水流中心定点注水 | Medium center-point pour |
| `small-small-circle` | 小水流小范围绕圈注水 | Gentle tight circular pour |
| `medium-small-circle` | 中水流小范围绕圈注水 | Medium tight circular pour |
| `large-small-circle` | 大水流小范围绕圈注水 | Strong tight circular pour |
| `small-wide-circle` | 小水流大范围绕圈注水 | Gentle wide circular pour |
| `medium-wide-circle` | 中水流大范围绕圈注水 | Medium wide circular pour |
| `large-wide-circle` | 大水流大范围绕圈注水 | Strong wide circular pour |
| `small-outward-spiral` | 小水流由中心向外螺旋注水 | Gentle outward spiral pour |
| `small-center-then-circle` | 小水流先中心定点后小范围绕圈注水 | Gentle center pour, then tight circle |
| `small-circle-then-center` | 小水流先小范围绕圈后中心定点注水 | Gentle tight circle, then center pour |

---

## How to Contribute a Community Voice Pack

1. **Test scripts first:** Open an issue with the **Voice Brew Guide Pack Contribution** template or start a GitHub Discussion before generating 2,000+ clips so native speakers can review all phrasing (especially brew methods and valve states).
2. **Match loudness & conciseness:** Keep spoken cues concise (`cueRate` ~ `+15%` to `+20%` or clear brisk delivery) and normalized so pouring stage cues complete within a few seconds without overlapping the next stage.
3. **Host large audio packs as Release/ZIP bundles:** Do **not** commit 2,000 `.mp3` binaries directly to git history. Package `Audio-<lang>.zip` and share the link/manifest in an Issue or Pull Request for testing and bundling into an upcoming release.

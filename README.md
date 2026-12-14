# Majid Pet - Ragna Community Pets

**Community-built Windows desktop companions for the Ragna platform.**

Ragna provides the local Agent and its activity events; this independent community repository turns those events into expressive desktop characters. It is not an official Ragna product. Fork this repository to customize an existing pet or create your own, then submit a pull request. See [Contributing](CONTRIBUTING.md).

**Build your own pet:** use the [Ragna Pet Creator skill](skills/ragna-pet-creator/SKILL.md) with your AI assistant. It defines mandatory 2.5D animation, Ragna state-driven behavior, semantic status colors and contribution tests.

Majid is an independent Windows desktop companion inspired by Ragna Pet. It reacts to local Ragna Agent events through expressive eyes, orange hair, and status-colored ear lights. It can coexist with the official Ragna Pet; no official installation files or runtime receipts are changed.

![Majid expression atlas](docs/gallery/expressions.png)

[Full expression gallery and individual transparent PNGs](docs/gallery/README.md)

## Choose your companion: Majid, Eskandar, Leni or Afto

Majid and Eskandar share a WPF engine; Leni uses an independent procedural WPF renderer. Each has its own application, preferences, position and sign-in task. Install any combination beside the official Ragna Pet.

| Majid | Eskandar |
| --- | --- |
| Orange-haired robot | Bald, expressive moustached cartoon character |
| Persian Dash Mashti / English | Colloquial Persian / Tabrizi Azerbaijani (Persian script) / English |
| Optional Baba Karam dance during idle | Optional lounging on a sofa in a T-shirt and shorts after 45 seconds of idle; sleep with a dream cloud after another 90 seconds |
| Hair and ear status lights | Moustache, eyebrows, full garment status colors, beret and round glasses; seated laptop scene when working |

![Eskandar expression atlas](docs/eskandar/expressions.png)

[Eskandar at work](docs/eskandar/working.png) · [Eskandar relaxing](docs/eskandar/rest.png) · [Eskandar dreaming](docs/eskandar/sleep.png)

From the repository folder in Windows PowerShell, install whichever character you prefer:

**Majid:**
```powershell
powershell -NoProfile -STA -ExecutionPolicy Bypass -File .\Companion.ps1 -Mode Install -Character Majid
```

**Eskandar:**
```powershell
powershell -NoProfile -STA -ExecutionPolicy Bypass -File .\Companion.ps1 -Mode Install -Character Eskandar
```

**Leni:**
```powershell
powershell -NoProfile -STA -ExecutionPolicy Bypass -File .\Companion.ps1 -Mode Install -Character Leni
```

![Leni expression atlas](docs/leni/expressions.png)

[Leni documentation and gallery](docs/leni/README.md)

Leni is a golden-brown-haired cartoon girl who writes stories, plays cello, crafts bead keychains and practices basketball while the local Agent works. Each observed mission keeps its chosen activity until completion. Her idle animations include ice cream, dance, rainbow skirt and sleeping on an inflatable lounge. She has a dedicated tray icon and a four-hour update check.

Run the corresponding commands to install any combination. To uninstall just one, use the same command with `-Mode Uninstall` and the corresponding `-Character` value. The default character is Majid for compatibility with existing instructions. Eskandar uses **Idle relaxation** and **Relax now** instead of dancing. Right-click **Personality / Language** to choose a language. The Azerbaijani dialogue pack is a first draft, open to native-speaker review. No character speaks on behalf of a real person.

### Eskandar wardrobe and accessories

The entire garment reflects the current state: blue for idle, teal for work, cyan/blue for connecting/updating, purple for approval/pairing, green for success, orange for warnings, red for errors, muted red for offline and pink for petted. A cream T-shirt is worn while relaxing or dreaming. The black beret and round clear glasses appear during approval/pairing, clear glasses during laptop work, and dark round sunglasses on success. Accessories disappear in other states. All graphics remain local WPF vectors.
### Eskandar motion

The companion interpolates the shared head, body pose, facial curves, garment colors, and accessory placement over 280–620 ms. Furniture layers move and crossfade. A new status interrupts the motion from its currently displayed frame. Sunglasses use a translucent 60% tint. While standing idle or awaiting approval, Eskandar occasionally waves for about 1.45 seconds. The first wave is randomized between 9 and 18 seconds; subsequent waves are 18–32 seconds apart while eligible. Work, rest, sleep and interaction interrupt the wave. Windows accessibility animation settings take priority.

[Native transition and wave frame preview](docs/eskandar/motion-preview.png)
## Afto — independent pirate cat companion

Afto 0.5 has a procedural WPF renderer, twelve animated poses, an optional hook and wooden leg, a telescope, a cutlass and a dedicated tray icon. Four selected original audio excerpts are included as a separate audio pack; the character supports manual playback, mute, occasional idle sounds and volume-envelope mouth animation. See [Afto installation and audio notices](afto/README.md).

```powershell
powershell -NoProfile -STA -ExecutionPolicy RemoteSigned -File .\afto\Install.ps1
```

Afto uses its own application and preferences; it does not replace Majid, Eskandar, Leni or the official Ragna Pet.

## Install on Windows

### Requirements

- 64-bit Windows 10 or 11.
- Windows PowerShell 5.1 and .NET Framework 4.x with WPF and its C# compiler (normally present on supported Windows systems).
- The official Ragna Agent and Pet installed and running for live event reactions and opening official controls.
- Permission to register a scheduled task for your own interactive Windows session.

### Installation

Clone this repository, or use **Code → Download ZIP** on GitHub and extract it. Open Windows PowerShell in the extracted project directory.

```powershell
git clone https://github.com/MohammadGhaheri/majid-pet.git
cd majid-pet
powershell -NoProfile -STA -ExecutionPolicy Bypass -File .\Companion.ps1 -Mode Install
```

If you downloaded the ZIP, skip the first two commands and run the third command in its extracted folder. The install script compiles the companion locally, validates the avatar, registers its own sign-in task and starts Majid. The execution policy argument applies only to that PowerShell process. Review the script before running it.

When both companions appear on your desktop, open the official Ragna panel and choose **Hide to tray**. Ragna remains active in the tray while Majid stays on your desktop.

### Using Majid

- Drag the avatar to reposition it; the location is remembered.
- Click once to pet Majid. Hair and face react when the companion is idle.
- Double-click Majid (or click the status label when visible) to open the official Ragna panel.
- Right-click Majid for its own tray, exit and Ragna controls.
- The status label is hidden while idle and appears below the robot during other states.
- The ear lights follow Ragna's status-color palette. Motion respects Ragna's reduced-motion preference.

Majid observes local task events read-only. It does not duplicate Ragna's actual controls, process approvals, claim rewards, or stop the Agent. The official Ragna app remains responsible for authentication, permissions, updates, and task execution. Some states are inferred from recent local events rather than the live official UI.

### Idle pipe break (Majid)

An optional cartoon pipe scene plays silently for 12 seconds after approximately two to three minutes of observed idle time, followed by a randomized 150-240 second interval. The pipe fades in and out, with more visible smoke puffs and a red-orange glowing ember. When Windows animations are disabled, the smoke and ember remain visible as a static illustration. It never overlaps the dance and is immediately removed on a state change. Right-click **Idle pipe break** to toggle it or **Pipe break now** to preview it while idle. The toggle is stored locally. This scene does not change Eskandar or the Ragna runtime.

![Idle pipe break](docs/pipe-preview.png)
### Pointer tracking and mouse-shake reaction (Majid)

Majid's eyes follow the cursor with a subtle, smoothly filtered gaze, even while working, dancing or enjoying an idle pipe break. The whole eye shifts by at most 2 horizontal and 1.2 vertical avatar units; most of the expression comes from the white highlights, which move within and resize to fit each eye. Rapid back-and-forth cursor movements (two direction reversals within 650 ms at approximately 1400 screen-independent pixels per second) trigger a brief, 1.05-second head wobble and golden stars. A 2.5-second cooldown prevents repeated reactions. These are independent visual overlays; they do not change Agent state, activity flags, accessory geometry, or activity clocks. Drag and landing reactions take precedence, and Windows accessibility animation settings are respected. Eskandar and Leni are unchanged.
### Pick-up and landing reactions (Majid)

Dragging Majid makes him look startled, dangle his arms and feet, and lean against the direction of movement. His ground shadow fades as he is lifted. Releasing him triggers a short damped balance correction with small dizziness stars, followed by a smooth return to his current Agent state. The landing reaction takes approximately 950 ms before the normal visual transition. Ear lights continue to represent the actual Agent state, and tasks are unaffected. Position is saved on release; ordinary clicks and double-clicks retain their existing purpose. Windows accessibility animation settings take priority. Eskandar keeps his existing dragging behavior.

![Pick-up and landing poses](docs/drag-preview.png)
### Smooth state transitions (Majid)

State changes use a short eased visual interpolation (140 ms for warning/error, 160 ms for success, 180 ms normally, 200 ms for idle). Eye sizes and positions, eye/ear colors, mouth and eyebrow paths, hair angle and scale, body transforms, accessory opacity and status text transition from the current displayed appearance. Interrupted transitions continue from the visible intermediate pose rather than jumping back to the previous state. The animation timer targets 16 ms during a transition and returns to 33 ms afterward. Agent state changes are not delayed. Windows accessibility animation settings take priority. The separate dance and pipe entrance/exit choreography is preserved; interrupted accessories fade out with the state transition. Eskandar remains unchanged.

![Native intermediate state frames](docs/transition-preview.png)
### Hard working (Majid)

After eight seconds of continuously observed working state, Majid keeps his focused face and blue ear lights, picks up a small wrench in his right hand and walks in place. A smooth 1.35-second gait alternates the feet while the free arm swings. The wrench follows the original short arm without stretching it. It disappears when the state changes. Right-click **Hard work animation** to toggle the feature; the setting is saved locally. This is a separate Majid animation, independent of Ragna's reduced-motion preference. The Windows accessibility animation switch takes priority: when disabled, the wrench is shown without walking. Eskandar keeps his own laptop scene.

![Hard working - native frames](docs/hardwork-preview.png)
### Idle dance

Majid puts on a tilted, charcoal-gray shapo (fedora) and performs a silent, eight-second dance inspired by Iranian 6/8 rhythm after 45 seconds of continuous idle time, followed by a 90-second break before repeating. The original choreography uses eight bars at 120 dotted-quarter BPM, accented counts 1 and 4, smooth half-second keyframe transitions, held poses, gentle weight shifts, open-arm gestures and a short-arm greeting at the beginning and end. The smaller, lighter hat leaves more orange hair visible and appears only during the dance, floating in and out with 650 ms eased transitions. Both original short arms retain their geometry throughout; the greeting rotates the right arm without stretching it. A new task still interrupts the dance immediately. The original character choreography draws on descriptions of Baba Karam in [Ava Dance Academy](https://avaacademy.dance/baba-karam/) and [Uniifit](https://uniifit.ir/babakerem-dance-training/), rather than reproducing a specific performance. It immediately returns to its normal pose when the Agent leaves idle or the companion is hidden. Right-click Majid and toggle **Idle dance** to enable or disable it; the choice is saved locally. Choose **Dance now** to preview it while idle, provided dancing is enabled.

The dance is a separate, opt-in/opt-out Majid animation (enabled by default), independent of the Ragna reduced-motion preference. The Windows accessibility animation switch still takes priority. No music, network requests, or Agent state changes are involved.

![Shapo dance preview - six native animation frames](docs/dance-preview.png)
### Personality and language

Majid's dialogue is local, not generated by a server. Persian (Dash Mashti, an informal friendly style) is the default personality. Right-click Majid and choose **Personality / Language** to switch between Persian and English, or reload a customized personality.

Each state has a pool of short phrases. Majid randomly chooses a phrase on a state change and keeps it until the next state; idle remains silent. The shipped packs are `personality.fa.json` and `personality.en.json`.

To customize without rebuilding, copy the desired pack to `%LOCALAPPDATA%\MajidPet\Companion\personality.fa.json` (or `personality.en.json`), edit the UTF-8 JSON, then use **Reload personality** from the context menu. Keep the existing state keys and arrays of plain-text strings (up to 72 characters each). Local overrides are preserved across reinstalls; invalid overrides fall back to shipped phrases.
### Updating and uninstalling

After pulling a newer version or extracting an updated ZIP, run the installation command again to rebuild and restart Majid only.

To stop Majid and remove its automatic sign-in task:

```powershell
powershell -NoProfile -STA -ExecutionPolicy Bypass -File .\Companion.ps1 -Mode Uninstall
```

This leaves the official Ragna installation untouched. Majid's local files remain under `%LOCALAPPDATA%\MajidPet\Companion` and can be removed separately if no longer needed.

## Tray icons and automatic updates

Each installed character displays its own face as a transparent Windows notification-area icon, rendered from the actual installed avatar. Right-click that tray icon to show or hide your pet, open Ragna, exit, or toggle **Automatic updates**. Updates are enabled by default and checked every four hours while the Windows user is signed in and the pet is running.

The updater checks the public main branch of this repository over HTTPS, compares the full commit ID against revision.txt, downloads that exact revision and builds/tests the new character in a separate staging directory. A failed build leaves the running version untouched. On deployment failure, the installer restores previous managed files and requests a restart of the previous version; a recovery backup is retained. Local preferences, custom dialogue packs and saved position remain untouched. Only the selected pet is restarted, not Ragna. No GitHub token is required. Automatic updates trust code published to this repository; they are not a signed-release verification system.

To disable updating, uncheck **Automatic updates** in the pet's tray menu. The updater log is update.log in the corresponding Companion directory. The updater skips checks when the pet is exited. Uninstall removes both scheduled tasks.
## Reproduce the expression gallery

```powershell
powershell -NoProfile -STA -ExecutionPolicy Bypass -File .\Gallery.ps1
```

The gallery uses the same WPF avatar and pose renderer as the live companion. It creates eleven transparent 600 × 600 PNGs and a 1280 × 1112 expression atlas under `docs/gallery`. It compiles a separate temporary executable and does not stop Majid or Ragna, access real task data, or simulate Agent events. The static error image includes the optional smoke effect, which is hidden in the live app when reduced motion is enabled.

## Project structure

| File | Purpose |
| --- | --- |
| `Companion.cs` | Independent companion, expressions, status palette, event reader and gallery renderer |
| `Companion.ps1` | Local build, install, stop and uninstall |
| `avatar.xaml` | Original vector artwork |
| `Gallery.ps1` | Reproducible offline gallery export |
| `docs/gallery/` | Atlas and individual poses |

Earlier patch and preview scripts (`Skin.ps1`, `Preview.ps1`, `ReleaseLauncher.ps1`) are historical experiments, **not the recommended installation path**. Ragna verifies its official runtime and may restore or restart it. Use the independent companion instead.

## Privacy and compatibility

No Ragna source code, tokens, private logs, configuration files or machine-specific data are redistributed. The artwork and generated gallery are original Majid project assets. Ragna's local event format may change with future releases, so compatibility is not guaranteed. Tested on the author's Windows machine with Ragna 2.0.0-alpha.49; a clean installation on a second machine has not yet been verified.

Unofficial community project, not affiliated with Ragna.


## License

[MIT License](LICENSE), Copyright (c) 2026 Mohammad Ghaheri. The MIT license covers all original code, artwork, characters (Majid, Eskandar and Leni), dialogue packs, animations and documentation in this repository to the extent the copyright holder owns the relevant rights. Commercial use, modification, redistribution and marketplace integration are permitted under MIT, with retention of the copyright and license notice. The license does not grant rights to third-party Ragna software or trademarks, or independent likeness/personality rights. Those rights remain with their respective holders.
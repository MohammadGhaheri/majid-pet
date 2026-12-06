# Majid Pet

**One robot. Eleven moods.**

Majid is an independent Windows desktop companion inspired by Ragna Pet. It reacts to local Ragna Agent events through expressive eyes, orange hair, and status-colored ear lights. It can coexist with the official Ragna Pet; no official installation files or runtime receipts are changed.

![Majid expression atlas](docs/gallery/expressions.png)

[Full expression gallery and individual transparent PNGs](docs/gallery/README.md)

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

### Updating and uninstalling

After pulling a newer version or extracting an updated ZIP, run the installation command again to rebuild and restart Majid only.

To stop Majid and remove its automatic sign-in task:

```powershell
powershell -NoProfile -STA -ExecutionPolicy Bypass -File .\Companion.ps1 -Mode Uninstall
```

This leaves the official Ragna installation untouched. Majid's local files remain under `%LOCALAPPDATA%\MajidPet\Companion` and can be removed separately if no longer needed.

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

# Afto 0.5 — افتو

An unofficial, independent Windows desktop pirate-cat companion for Ragna. No official Ragna files are modified. Twelve procedural WPF poses, optional hook and peg leg, telescope, cutlass, subtle cursor gaze, independent tray icon, and four user-reviewed original sound excerpts.

![Afto — native renderer pose gallery](../docs/afto/expressions.jpg)

Twelve poses exported from the actual WPF renderer on Windows. The gallery is a static preview, not a separate character design.

## Installation

Windows 10/11 x64, Windows PowerShell 5.1 and .NET Framework WPF are required. Exit any existing Afto instance from its own tray menu before installing. From the repository root:

```powershell
powershell -NoProfile -STA -ExecutionPolicy RemoteSigned -File .\afto\Install.ps1
```

The installer compiles and self-tests in a separate temporary directory, then installs into `%LOCALAPPDATA%\AftoPetPreview` and starts the independent companion. It preserves existing preferences and position. It does not configure automatic startup or update tasks. Start again by running `AftoCompanion-v05.exe` in that folder.

## Audio

Right-click Afto → **صدای افتو** to select a clip, stop sound, mute or toggle occasional idle sounds. The automatic interval is randomized to 240–420 seconds after playback; the catchphrase is manual only. Automatic sound is suspended when working or hidden. Mouth motion follows the original WAV amplitude envelope, not phoneme-level lip sync.

| Clip | Duration | Source |
|---|---:|---|
| afto-laugh-001.wav | 2.64 s | [Instagram](https://www.instagram.com/p/DMQkSYLNZKP/) |
| afto-laugh-002.wav | 1.20 s | [Instagram](https://www.instagram.com/reel/DP4bHukgEMg/) |
| afto-reaction-001.wav | 8.50 s | [Instagram](https://www.instagram.com/p/DMQkSYLNZKP/) |
| afto-catchphrase-001.wav | 9.00 s | [Instagram](https://www.instagram.com/reel/DR9KyAJjRiL/) |

All four are original excerpts reviewed by the user; no synthesized or imitated voice, no rejected samples. Some source background audio may remain. The files are byte-identical to the selected local WAVs. The MIT license covers original software code, not third-party recordings, the television character or trademarks. Rights remain with their respective holders; redistribution or reuse requires appropriate rights/permission. No affiliation or endorsement is claimed.

## Local validation

The installed 0.5 preview on Leni compiled successfully and passed twelve procedural poses, tray-icon checks and decoding/envelope validation of all four WAVs. Actual speaker output and phoneme synchronization are not established by that self-test.

Video suggestions and video menus are temporarily disabled; audio and animations remain available.

# Majid Pet
A lightweight original orange-haired robot skin for the Windows Ragna desktop companion. It uses the installed WPF runtime, not a second application. The underlying UI, agent, menus, permissions, notifications, companion inventory and existing motion logic stay in place.

## Usage
Run from Windows PowerShell in this repository:
```powershell
powershell -NoProfile -STA -ExecutionPolicy Bypass -File .\Skin.ps1 -Mode Check
powershell -NoProfile -STA -ExecutionPolicy Bypass -File .\Skin.ps1 -Mode Apply
```
Restart the Pet only, not the Agent. To revert, use the same command with `-Mode Restore` and restart the Pet. The installer stores a local backup outside the repository. It refuses incompatible layouts and does not overwrite an updated, unmodified runtime on restore. Ragna updates may overwrite the skin; re-check compatibility before reapplying.

## Scope
Original vector art and visual state adapter only; no Ragna source, tokens, user logs or machine configuration are distributed. Hair reacts to working, error, success and offline state. Smoke is a visual error indicator. Toolbox animations are not included in this initial appearance-only release. No external runtime dependencies.

Unofficial customization, not affiliated with Ragna.

## Compatibility warning
Ragna alpha.49 verifies its installed Pet files against the official release manifest and automatically repairs modified files, so the patch is not a persistent installation. Do not disable or modify integrity checks. Keep the official runtime intact for normal use; the visual state tests can be run with Test-Visuals.ps1. A supported skin extension point is needed for durable native integration.

The visual layer maps 12 native states to expressions, eye color, hair poses and movement. Hearts and floating expression symbols are replaced by facial and hair reactions. Existing cursor tracking and blinking are preserved.

## Local copy preview
Preview.ps1 -Mode Start builds a local copy of the installed Pet outside the repository, applies the skin and starts the preview instead of the original UI. The signed official installation, Agent process and official startup task remain unchanged. The preview does not emit an official runtime receipt. On an official restart request it closes and hands control to the stock Pet. Use Preview.ps1 -Mode Restore to return to the official Pet at any time. This is a temporary preview, not a permanent replacement. Local vendor files are never published.

## Optional release launcher
Run ReleaseLauncher.ps1 -Mode Install to register a per-user Windows task that checks every two minutes for a new official Pet version and a fresh matching runtime receipt. It attempts the local preview once per new version, only after official startup is confirmed. It never writes official files or receipts, and does not retry if the official Pet takes over again. The preview remains temporary. Use ReleaseLauncher.ps1 -Mode Uninstall to remove the task. The current installed version is recorded as baseline, not treated as an update.

## Independent companion (recommended local mode)
Companion.ps1 -Mode Install compiles and installs the independent Majid desktop companion alongside the genuine Ragna Pet. It disables the previous replacement launcher and overlay tasks. Hide the official Pet using its own Hide to tray control; Majid stays visible independently. Click the Majid status badge or double-click the avatar to open the official controls using Ragna's existing Show event. Majid observes local task events read-only and has its own drag, facial reactions, tray and exit controls. It does not duplicate official panels, submit companion rewards or alter signed runtime receipts. It respects the Ragna reduced-motion preference. Use Companion.ps1 -Mode Uninstall to stop and remove its startup task. No official files are redistributed.

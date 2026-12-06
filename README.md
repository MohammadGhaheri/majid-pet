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

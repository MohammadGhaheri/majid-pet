# Leni desktop companion

**Four creative activities. Twelve animated poses.** Version 2.14.

![Leni native expression atlas](expressions.png)

Leni is an original independent Windows desktop companion inspired by Ragna Pet. The cartoon is drawn live with WPF vector shapes, not a static photo or sprite sheet. She has golden-brown hair, expressive eyes, and state-dependent wardrobe colors.

## Activities and interactions

| Activity | Behavior |
|---|---|
| Story writing | Writes in an open notebook; shows a book when the task succeeds |
| Music | Plays cello with moving bow and fingers |
| Keychain crafting | Threads colorful beads and shows the finished keychain |
| Basketball | Dribbles and shoots on successful completion |
| Idle | Dance, eat ice cream, display rainbow skirt |
| Rest | Recline on an inflatable lounge with a dream cloud |

Leni chooses an activity on a new observed task ID, avoids immediate repetition, and retains the activity until the task ends. Work intensifies after eight seconds; success and failure have separate reactions. Thinking and approval events are not independently recognized in this version. All movements are silent. Right-click for previews (Persian menus); click to pet, drag to move, or use the dedicated tray icon.

## Installation

From the repository root in Windows PowerShell, with .NET Framework 4.x/WPF on 64-bit Windows 10 or 11:

```powershell
powershell -NoProfile -STA -ExecutionPolicy Bypass -File .\Companion.ps1 -Mode Install -Character Leni
```

The installer stages a local build and self-test, preserves the existing position, and verifies a matching interactive process and readiness PID. Legacy versioned Leni tasks are migrated; previous executable files are retained. The official Ragna app and other characters remain independent. Review the source before installation.

Stop or uninstall:

```powershell
powershell -NoProfile -STA -ExecutionPolicy Bypass -File .\Companion.ps1 -Mode Stop -Character Leni
powershell -NoProfile -STA -ExecutionPolicy Bypass -File .\Companion.ps1 -Mode Uninstall -Character Leni
```

Uninstall removes Leni's sign-in and update tasks, not its saved preferences. The updater checks the public main branch every four hours while Leni is running. To opt out, create `auto-update.json` in `%LOCALAPPDATA%\LeniPet\Companion` containing `{"enabled":false}`.

## Reproduce the gallery

```powershell
powershell -NoProfile -STA -ExecutionPolicy Bypass -File .\leni\Gallery.ps1
```

Exports twelve transparent 600×600 PNGs and a labeled atlas using the same native renderer; does not interact with running pets or task data.

## Source and verification

- [Renderer](../../leni/Companion.cs)
- [Installer](../../leni/Install.ps1)
- [Gallery generator](../../leni/Gallery.ps1)

Verified on Windows: sanitized source compiled, 12 pose self-tests including success/failure frames, tray icon, native gallery generation, migration from the locally installed 2.14, interactive startup and update task registration. Clean-machine installation, deliberate rollback fault injection and uninstall were not tested during this release. Task events are inferred from the locally observed Ragna event log; no log content is published. This is an unofficial community project, not affiliated with Ragna.

[MIT license](../../LICENSE).

# Leni desktop companion — integration draft

Leni is an original procedural 2.5D WPF character with golden-brown hair, expressive eyes, and state-dependent wardrobe colors. It is an independent companion inspired by Ragna Pet, not a modification of the official client.

## Existing local version

Version 2.14 was compiled, tested (12 rendered poses), and launched on a Windows machine on December 11, 2026. Its source is not yet imported into this repository. This branch is not a downloadable release.

Activities: story writing, cello practice, bead keychain crafting, and basketball. Existing leisure poses include dancing, eating ice cream, displaying a rainbow skirt, and sleeping on an inflatable lounge. Work activity selection is tied to observed task IDs; success and failure have separate visual reactions. Distinct thinking/approval states are not yet verified.

## Release checklist

- [ ] Retrieve the exact local 2.14 C# source and verify it against the deployed version.
- [ ] Remove personal identifiers, device paths, logs and other private data; retain original artwork and license notices.
- [ ] Import the renderer under `leni/Companion.cs`, preserving the independent mutex and settings.
- [ ] Add a common readiness PID marker, installer/uninstaller, and native PNG gallery generator. Ensure `-Character Leni` compiles the Leni source rather than the Majid/Eskandar engine.
- [ ] Migrate previous local installations safely (legacy versioned executables and scheduled task action); preserve position and roll back to the exact previous action on failure.
- [ ] Integrate the existing opt-out-aware four-hour updater, without changing other characters or official Ragna files.
- [ ] Validate build, all poses, task lifecycle, tray icon, clean installation, upgrade, rollback and uninstall on Windows.
- [ ] Add gallery and installation command to the main README only after the above checks pass.

The shared installer deliberately rejects Leni on this draft branch until the actual source and migration are ready. No personal data or device logs belong in this repository.

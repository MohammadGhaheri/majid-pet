---
name: ragna-pet-creator
description: Create, customize, test and contribute animated 2.5D Windows desktop companions for the Ragna Agent platform. Use when a user wants a new Ragna pet or to modify an existing character.
---

# Ragna Pet Creator v1.0

Canonical repository: https://github.com/MohammadGhaheri/majid-pet

Read design-standard.md, ragna-integration.md and testing-checklist.md before implementation. This is an independent community project, not the official Ragna product.

## Workflow
1. Discover the user's character name, silhouette, colors, personality, language, hobbies, reference artwork (if any), and desired status-bearing body part. Ask only missing questions; propose defaults. Determine target Windows machine and available Ragna MCP access.
2. Inspect the current repository and existing character implementations. Identify a compatible renderer and actual Agent event/health interfaces; never guess schemas.
3. Propose a concept and state/behavior matrix, including all mandatory operational states. Obtain visual feedback before substantial implementation.
4. Implement a real 2.5D procedural character using WPF/C# and XAML where appropriate. Separate rig, state reducer, rendering, preferences and audio. No animated flat photo, GIF-only or sprite-only substitute.
5. Compile and run local self-tests. Use authorized Ragna MCP on the selected Windows machine to preview; if unavailable provide commands and report unverified checks. Never alter official Agent files or other pets.
6. Iterate from user feedback. Keep operation state separate from drag, gaze, idle animations and audio.
7. Package source, installer, README, screenshots, state matrix, tests and rights notices in a unique character directory. Use isolated process, settings, tray and install paths.
8. After user approval, publish to their fork/branch and create a pull request to the upstream repository. Do not promise merge or force-push. Preserve other contributors' work.

Use templates/character-spec.md to record decisions. Acceptance requires a real animated 2.5D rig, authentic Ragna activity-driven behavior AND a visible semantic color-bearing component. Report unsupported event capabilities, tests not run, and any deviations explicitly. Do not claim completion based on a static concept or a successful compile alone.

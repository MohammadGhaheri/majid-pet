# Acceptance checklist

Record PASS / FAIL / NOT RUN and evidence for each check. Do not substitute self-test for actual desktop verification.

- [ ] Windows build and installer succeed with documented prerequisites.
- [ ] Transparent 2.5D procedural rendering; independently articulated parts, consistent lighting and smooth transitions.
- [ ] All states in ragna-integration.md have tested poses and visible accent colors; distinguish without color alone.
- [ ] Simulated reducer tests: task start/end, success/failure, overlap, duplicate/replayed/out-of-order events, partial records, stale state, disconnect/reconnect, unknown, approval and update where supported.
- [ ] Live tests verify actual supported Agent signals; document unsupported mappings and do not claim live coverage from simulation.
- [ ] Working state persists through drag, gaze, manual preview and idle timer; idle never masks error/offline/approval.
- [ ] Tray show/hide/exit, position/settings persistence, reduced motion, optional startup/update settings.
- [ ] Audio if present: mute, manual playback, no unsolicited video, asset rights.
- [ ] Clean install/update/uninstall affect only this character; official Ragna and other pets remain intact.
- [ ] Test CPU/memory and responsiveness during idle/work and on multiple screen scales.
- [ ] User approves live appearance; include screenshots, installation steps, known limitations and rights/credits in PR.

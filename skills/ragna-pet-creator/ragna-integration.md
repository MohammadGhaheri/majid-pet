# Mandatory Ragna state and behavior contract

Project palette (not an official Ragna palette). Each character MUST define a distinct behavior plus a visible status accent for every row. The displayed operational state must be driven by verified runtime evidence, not random selection.

| State | Accent | Required behavior intent |
| --- | --- | --- |
| idle | #60A5FA | Ready, relaxed breathing and optional hobbies |
| thinking | #A855F7 | Concentration, contemplative pose |
| working | #14B8A6 | Sustained purposeful activity |
| searching | #22D3EE | Investigative motion |
| connecting | #3B82F6 | Connecting indicator |
| awaiting_approval | #C084FC | Attention/request gesture |
| success | #22C55E | Brief positive outcome |
| warning | #F59E0B | Cautious attention |
| error | #EF4444 | Clear negative outcome |
| offline | #6B7280 | Disconnected, low-energy/desaturated |
| updating | #38BDF8 | Update progress or indeterminate cycle |
| sleeping | #64748B | Optional local idle overlay, never replaces operational status |
| unknown | neutral gray | Explicit unknown/stale status, not idle |

## Adapter requirements
Inspect the installed Agent version, capabilities and repository sources. Afto currently reads local %LOCALAPPDATA%/Ragna/Agent/events.jsonl with read-only shared access and parses task_started, task_succeeded, task_failed with taskId and ts. This demonstrates only these event types; it does not prove that the other semantic states have corresponding events. Verify actual event names and health signals on target version. Do not infer offline solely from lack of new events; an idle Agent may emit nothing. Use verified health/connectivity evidence, otherwise unknown. Do not invent thinking/searching from a randomized working animation. Unsupported states must be documented and simulated for visual tests; never presented as live. Full live coverage is an acceptance goal, and missing capability must be explicitly reviewed before release.

## State reducer
Keep connectivity, active task identities, outcomes and interaction overlays separate. Track concurrent task IDs, deduplicate events, handle replay, partial JSONL lines, rotation, stale data and reconnect. Use bounded reads and no network telemetry by default. Offline/unknown overrides stale operational claims; confirmed approval and active errors/warnings take priority over entertainment; active tasks remain active until reliable terminal evidence. Brief success/error presentation must not erase concurrent work. Reconcile on reconnect. Local idle/sleep/gaze/drag/audio never overwrite the operational state. Interpolate pose and accent on transitions. Preserve reduced-motion preferences. Do not write to Agent logs or settings.

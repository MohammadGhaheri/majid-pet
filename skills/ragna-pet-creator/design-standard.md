# Mandatory 2.5D visual and motion standard

- Transparent desktop overlay; layered vector geometry, highlights, gradients, soft shadows and consistent light direction. Maintain a recognizable silhouette at normal desktop size.
- Independently articulated head, torso, limbs, eyes, eyelids, pupils, brows, mouth and character-specific props as applicable. Nonhuman anatomy may use equivalent independently moving parts.
- Use transforms, pivots, interpolation and procedural motion rather than moving a single flattened picture. Concept images may guide design but are not the runtime renderer.
- Smooth transitions from the currently displayed pose; no abrupt resets. Target 280–620 ms where appropriate; reduced-motion mode takes precedence. Render with bounded resource use and elapsed-time animation.
- Subtle gaze tracking, blinking, breathing and idle behavior; drag reaction and settling must preserve operational status. Provide tray icon, show/hide/exit, position persistence, optional startup and optional update checks. Never auto-install unreviewed external scripts.
- Choose at least one clearly visible status-bearing component (ear lights, clothes, flower, scarf, etc.). Its semantic colors follow ragna-integration.md. Preserve identity colors elsewhere. Do not rely on color alone: pose/expression and accessible text must also convey state.
- Audio is optional, separately licensed, muteable and independent of video. No unwanted media popups. Use original or properly authorized assets.

# Implementation Notes – First Attempt Feature

## Scene Bootstrap
- Add an empty `GameBootstrapper` object in the `Init` scene to async-load `Slough_FirstAttempt`.
- For rapid iteration, you can make `Slough_FirstAttempt` the default scene in Build Settings.

## Checkpoint Flow
- Place `Checkpoint` triggers before and after major puzzles. Each checkpoint should reference the shared `CheckpointManager` and a distinct `respawnLocation` child transform.
- Hazards (`Hazard` script) must be triggers layered as `Hazard`. Ensure they call `RequestRespawn` on collision with the player.

## Lantern Puzzle Assembly
1. Create a lever prefab using `Interactable` and point it to the `LanternPuzzle` component.
2. Anchor `lantern` and `loweredPosition` transforms; assign stepping stone `GameObjects` to `revealObjects` for activation.
3. Link a `Light2DController` so intensity ramps when the lever is pulled.

## Mobile Considerations
- Replace the default input axes with Unity\'s Input System or bespoke touch controls in a future iteration. Current scripts assume legacy axis input for quick prototyping.
- Target 30 FPS lock with dynamic resolution enabled on mobile builds.

## Testing Checklist
- Player reaches the Wicket Gate from spawn without manual inspector tweaks.
- Respawning returns control within 1.5 seconds after death.
- Lantern puzzle reveals safe platforms and boosts light intensity.
- Whisper sequence triggers at each checkpoint.

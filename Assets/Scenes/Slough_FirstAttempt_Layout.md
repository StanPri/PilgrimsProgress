# Slough_FirstAttempt Scene Blockout

## Required Hierarchy
- `Systems`
  - `CheckpointManager` (attach `CheckpointManager` script; assign Player, Fade Canvas)
  - `AudioManager`
  - `PostProcessVolume`
- `Player`
  - `Christian` prefab (contains `PlayerController`, `PlayerAnimationController`, `PlayerInteractor`)
- `Environment`
  - `SpawnBasin`
  - `FallenTree`
  - `LanternPuzzle`
  - `FloodSurge`
  - `WicketGate`
- `Lighting`
  - Global 2D Light
  - Local Lantern Lights

## Scripting Hooks
- Each checkpoint uses `Checkpoint` script and registers with the manager in `Awake`.
- Hazards call `CheckpointManager.RequestRespawn()` via `Hazard` script trigger volumes.
- Lantern puzzle toggles `revealObjects` (stepping stones) and ramps light intensity.

## TODOs for Level Artist
- Replace placeholder cubes with sculpted geometry.
- Bake light cookie textures in 1k resolution.
- Add background parallax cards with fog planes.

## Audio
- Ambient loop: `Audio/Loops/swamp_drone.wav`
- Triggered: `Audio/OneShots/lantern_drop.wav`
- Player VO placeholder set via `WhisperPlayer` component.

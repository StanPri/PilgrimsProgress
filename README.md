# Pilgrim\'s Progress Limbo-like

Build a mobile-focused side-scroller that blends John Bunyan\'s Pilgrim\'s Progress with Limbo\'s atmospheric, physics-driven gameplay. This repo contains the first-attempt feature scaffolding targeting the Slough of Despond level slice.

## Requirements
- Unity 2021 LTS or newer with Universal Render Pipeline template
- Cinemachine, TextMeshPro packages
- Mobile build support (iOS/Android) installed in Unity Hub

## Getting Started
1. Clone the repo and open the project in Unity Hub.
2. When prompted, upgrade project materials to URP.
3. Open `Assets/Scenes/Slough_FirstAttempt.unity` (create the scene if missing and follow `Assets/Scenes/Slough_FirstAttempt_Layout.md`).
4. Create a `Christian` prefab:
   - Add `PlayerController`, `PlayerAnimationController`, `PlayerInteractor`, `Rigidbody2D`, and capsule `Collider2D`.
   - Assign `groundCheck` child transform and audio sources.
5. Drop prefabs and puzzle pieces outlined in the layout doc to produce a reachable path from spawn to the Wicket Gate.

## Repository Layout
- `docs/feature_firstAttempt.md` – design brief and acceptance criteria for the Slough of Despond slice.
- `Assets/Scripts/Player` – player locomotion, animation, and interaction code.
- `Assets/Scripts/Environment` – puzzle, hazard, and lighting controllers.
- `Assets/Scripts/Systems` – checkpoints, bootstrap, and narrative whisper utilities.
- `Assets/Scenes/Slough_FirstAttempt_Layout.md` – scene assembly checklist for level artists.

## Next Steps
- Replace placeholder art with silhouette-friendly meshes and sprites.
- Author WhisperLine ScriptableObjects and assign to the `WhisperPlayer` for narrative cues.
- Implement atmospheric VFX (fog planes, particle systems) and dynamic audio mixing.

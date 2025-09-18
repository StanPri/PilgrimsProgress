# Feature: First Attempt – Pilgrim's Progress Limbo-like

## Vision
Create a moody 2.5D side-scrolling experience where Christian traverses the Slough of Despond. Gameplay mirrors Limbo's silhouette aesthetic and physics-heavy puzzles while maintaining the allegorical themes of Pilgrim's Progress.

## Experience Pillars
- **Atmospheric Allegory** – every obstacle symbolizes emotional or spiritual hurdles from Bunyan's narrative.
- **Precision Platforming** – slow, deliberate movement with physics-based traps reminiscent of Limbo.
- **Minimalist Storytelling** – environmental cues and short monologue whispers replace explicit exposition.

## Setting & Narrative Slice
- **Chapter**: Slough of Despond.
- **Objective**: Reach the foot of the Wicket Gate by crossing treacherous marshland.
- **Key Beats**:
  1. Christian awakens knee-deep in the Slough.
  2. Encounters drowning pilgrims (background silhouettes) illustrating despair.
  3. Uses discarded debris to create a path.
  4. Rescued by Help NPC at the gate.

## Core Mechanics (MVP)
- **Movement**: walk, jump, crouch. Sluggish acceleration to evoke weight.
- **Interaction**: push/pull physics objects, operate levers.
- **Hazards**: sinking mud pits, collapsing platforms, dripping tar.
- **Light Guidance**: distant lanterns highlight objectives.
- **Checkpoint System**: subtle glow that reactivates when touched.

## Core Loop
1. Observe silhouetted environment for path clues.
2. Navigate platforming challenge while avoiding hazards.
3. Manipulate physics objects to create safe footing.
4. Reach next checkpoint; receive whispered scripture hint.

## Visual Direction
- Monochrome palette with high contrast fog.
- Foreground silhouettes for interactables; midground parallax bog, background distant city lights.
- Particle systems: drifting mist, falling embers.

## Audio Direction
- Ambient drones, distant thunder, sporadic church bell motifs.
- Foley-heavy feedback: squelching mud, creaking timbers, cloth rustle.
- Whispered VO for narrative cues (record later; placeholder text-to-speech acceptable).

## Level Layout Sketch (Flow)
1. **Spawn Basin**: tutorial; player learns to jump over shallow pits.
2. **Fallen Tree Bridge**: push log to span gap.
3. **Hanging Lantern Puzzle**: pull lever lowering lantern that reveals safe stepping stones.
4. **Flood Surge Escape**: timed platform collapse leading to checkpoint.
5. **Wicket Gate Approach**: Help NPC extends hand; triggers transition cutscene.

## Technical Scope (Unity 2021 LTS+)
- **Scene**: `Scenes/Slough_FirstAttempt`.
- **Camera**: Cinemachine 2D virtual camera with slight handheld noise.
- **Character Controller**: Custom 2D controller using `Rigidbody2D` with mass dampening.
- **Physics Objects**: Use `Rigidbody2D` + `BoxCollider2D`; hints via `Outline` post-processing.
- **Lighting**: URP 2D lights; global fog via `Volume` + `ExponentialFog`.
- **Audio**: `AudioMixer` with reverb bus to simulate open swamp.

## Feature Acceptance Criteria
- Player can traverse from spawn to gate without soft locks.
- Minimum three unique physics interactions (log push, lever, crate stacking).
- Checkpoint and respawn flow resets player with minimal load hitch.
- Atmosphere matches Limbo-like contrast (use post-processing profile `PP_MarshDespair`).

## Deliverables for First Attempt
- Playable Unity scene with placeholder art (silhouettes) and blockout meshes.
- Scripts: `PlayerController`, `Interactable`, `Pushable`, `Checkpoint`, `LanternPuzzle`.
- ScriptableObjects for whisper lines to enable later localization.
- Basic menu stub launching directly into the scene.

## Open Questions
- Do we integrate dialogue UI or keep VO-only?
- Should collectibles (e.g., faith tokens) act as optional guidance?
- Multiplayer or single-player only for MVP?

## Next Milestones After First Attempt
1. **Vertical Slice polish** – replace placeholders, add custom animations.
2. **Narrative expansion** – extend to Wicket Gate encounter with cutscene.
3. **UX & onboarding** – tooltips, vibration cues, accessibility options.

# Apartment 13
Unity first-person psychological horror, PSX style.

## Current direction (subject to change)
- Source of truth: Docs/Game_Bible.docx
- Other documents are older ideas. Don't build from them unless I ask.

## Decided
- Use existing PSX assets only.
- Cozy apartment, scary corridor.
- No permanent HUD.

## Not decided yet
- Character names, ending, how clues work.
- Ask me. Don't invent these.

## Working rules
- Explain your plan before editing.
- One task at a time. Change only what I ask.
- Don't write story or dialogue.

## Current state (scripts written, not verified in Play Mode)
- Exists: movement, camera, interaction, fatigue, coffee mug and machine,
  stalker (`CatchPlayer()` guarded to fire once, `OnPlayerCaught` event,
  `StopStalker()`, warning muted while brewing), clue pickup, evidence board
  (sets `PlayerFatigue.isWorking`, suppresses `Q` drop on board exit),
  exit door, fatigue effects (phantom cues muted while brewing),
  `EndingScreenController` (Escape / Game Over panels with Restart, stops
  stalker on escape), and `InteractionPromptUI` (`[E]` prompt only).
- Single HoldPoint for mug and clues is already implemented. Don't rebuild it.
- InteractiveTask is the old laptop assignment (still on `Laptop` in the
  prototype area). EvidenceBoardTask replaces it. Don't delete it without asking.
- PSX colliders applied via 34 Prefab Variants in `Assets/Prefabs/PSX/`
  (floors, walls, L-corners, doorways, window, stairs, large furniture;
  7 small decorative props skipped).
- Active working scene copy: `Assets/Scenes/SampleScene_Copy.unity`
  (original `SampleScene.unity` still has the prototype layout with the
  PSX prefab variants swapped in; `SampleScene_Copy.unity` is not yet in
  Build Settings, which Restart needs).
  - Removed duplicate/redundant walls: `wallHalfWallpaper2 (11)`–`(13)` and
    `wallTurnWallpaper2`.
  - Added 23 PSX ceiling pieces under `Ceiling` (plaster/tiles/concrete).
  - Added `StairwellBlocker` invisible BoxCollider across the stairwell entrance.
  - Bathroom door (`doorWood`) opened inward with no leaf collider; other 9
    door leaves have BoxColliders as scene overrides.
  - Moved `Player`, `Enemy`, `HallwaySpawn`, 4 `Phantom` markers,
    `Coffee Machine`, `CoffeeMug`, 3 `CluePickup`s (`Cube`, `Cube (2)`,
    `Cube (3)`), and `EvidenceBoardTask` (`Cube (1)`) into the PSX
    apartment/corridor.
  - Wired `EvidenceBoardTask.playerFatigue = Player`.
  - Wired `FatigueSensoryController` (`Player`, `Global Volume` with
    `Vignette` + inactive `DepthOfField`, 2D `breathingSource`, dedicated
    3D child `PhantomAudioSource`, 4 `Phantom` spawn points). Audio clips
    (`heavyBreathingLoop`, `phantomCues[]`) still need to be supplied.
  - Added `EventSystem` and `ScreenCanvas` with inactive `EscapePanel`,
    `GameOverPanel` (wired to `RestartGame()`), and `InteractionPrompt` (`[E]`).
  - Baked `PSX_NavMeshSurface` (`Assets/Scenes/SampleScene_Copy/NavMesh-PSX_NavMeshSurface.asset`)
    with `PhysicsColliders`; `doorWood (1)/doorWood.001` excluded via
    `NavMeshModifier` so the stalker paths cleanly into the apartment.
- Not built / waiting on approval:
  - Hinged/openable PSX doors (`doorWood (1)` entry, `doorWood` bathroom)
    with E-to-open, sound, `NavMeshObstacle` carving, and stalker breach.
  - Moving/linking `ExitDoorController` from prototype `DoorHinge (3)/Door (2)`
    into the apartment and assigning `evidenceBoard` (+ clips/indicator).
  - Interior lighting in the PSX apartment and corridor (plan pending).
  - Adding `SampleScene_Copy.unity` to Build Settings for Restart.
  - Supplying missing audio clips (breathing, phantom cues, coffee brew,
    exit door rattle/unlock).
  - Play Mode verification and minor geometry/prefab polish (duplicate
    colliders on clue cubes, stray `DebugUIHandlerVBox` on `Cube (2)`,
    bathroom south wall step, furniture y-offset of -0.05 m, exterior void
    beyond stairwell/corridor doors).
- Don't rewrite working systems. Extend them.
## Unity rules
- Check the Unity version and render pipeline before writing code.
- After editing scripts, check the Console and fix new errors.
- Prefer [SerializeField] private over public fields.
- Cache GetComponent and Find calls; don't use them every frame.
- One responsibility per script.
- Don't rename serialized fields without [FormerlySerializedAs].
- Use prefabs for repeated objects.
- Never move, rename or delete assets outside the Unity Editor tools,
  and never touch .meta files by hand.
- Don't edit third-party packs; make prefab variants.
- Don't add packages without asking.
- Keep existing behaviour unless I ask to change it.
- Say what you tested and what you didn't.
# Mine Now — Core Loop Prototype

> THROWAWAY PROTOTYPE: validate the risk-window state model and a single A/B/C tutorial encounter.

## Question

Can a player read `Phone Exposed + Attention Narrowed`, then understand the race between the two-second steal and the 2.4-second expansion from 45° attention to 360° alertness?

## Run

1. Open `Assets/_Project/Prototype/Scenes/CoreLoopPrototype.unity`.
2. Set the Game view to 16:9.
3. Enter Play Mode.
4. Play Mode begins with the single A/B/C tutorial. Only the cyan-marked tutorial target can be selected at each step.
5. After the tutorial, click any NPC to Focus. Click another NPC to switch directly; click empty ground or Cancel to unselect.
6. Press `F1` to restart the Tutorial or switch to Stable, Attention Returns, and Phone Hidden free-play scenarios.
7. While the thief is idle, press `F2` to toggle the East → North → West → South movement preview.

`CoreLoopPrototype` is also the enabled Build Settings scene, so a standalone build starts in the playable prototype rather than the empty sample scene.

Normal play UI deliberately shows no criteria labels, crowd status, or success chance. The progress bar reports the duration of the physical stealing action, not the probability of success. The F1 panel is a prototype-only state inspector, and the F2 movement preview is a temporary art-review control.

The thief walks in cardinal directions only. Its approved north, south, and west Start/Loop/Stop clips play at 12 fps; east reuses the west sequence with horizontal flipping. Arrival is followed by a short beat and a 41-frame directional stealing animation at 12 fps (about 3.42 seconds); east again mirrors west. There is no hidden grace timer: the expanding yellow shape is the reaction clock. If it reaches a full 360° at any point after Send, the thief is caught immediately; if stealing completes first, the attempt succeeds.

The living-vignette slice uses lightweight sprite performance rather than a full Animator system: four ambient pedestrians follow staggered cardinal routes and pause when Focused, one horizontal walker uses cleaned 160×160 Start/Loop/Stop clips with automatic left/right flipping, and a non-selectable passerby uses its own 31-frame west-facing Start/Loop/Stop walk to enter from the right before stopping at its mark and looping a 16-frame west-facing dance at 12 fps. The friend talks/gestures/turns/walks away, Target C visibly turns from the friend toward the street during awareness recovery, and the thief plays full directional walk sequences. These performances are prototype-only evidence for deciding which animations deserve production art.

## Exit criteria

After trying all three scenarios, record whether the phone flash, awareness indicator, approach timing, and Abort decision were readable in `NOTES.md`. Delete or absorb this prototype after the interaction has answered the question.

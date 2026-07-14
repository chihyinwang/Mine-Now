# Mine Now — Core Loop Prototype

> THROWAWAY PROTOTYPE: validate the risk-window state model and a single A/B/C tutorial encounter.

## Question

Can a player read `Phone Exposed + Attention Narrowed`, then understand the race between the two-second steal and the 2.4-second expansion from 45° attention to 360° alertness?

## Run

1. Open `Assets/_Project/Prototype/Scenes/CoreLoopPrototype.unity`.
2. Set the Game view to 16:9.
3. Enter Play Mode.
4. Play Mode begins with the guided A/B/C tutorial and its top dialogue plus bottom action UI.
5. Target A is `Target01` using a phone in the upper-left. The first Target02/Target03 pair demonstrates a successful steal; a second pair below demonstrates failure when attention returns too early.
6. Each `CONTINUE` prompt pauses world time until it is pressed. `SEND` and `ABORT` pulse when the tutorial needs them.
7. Selected targets use a cyan triangle above the head, the thief uses an orange triangle, and awareness is shown as a foot-anchored yellow ellipse.
8. Between the first and second attempt, the thief keeps their current position and walks naturally to the next target at a fixed world speed.

Legacy crowd targets and the old dancing passerby remain in the prototype source for reference, but they are not spawned in the active tutorial configuration.

`CoreLoopPrototype` is also the enabled Build Settings scene, so a standalone build starts in the playable prototype rather than the empty sample scene.

Normal play UI deliberately shows no criteria labels, crowd status, or success chance. The progress bar reports the duration of the physical stealing action, not the probability of success. The F1 panel is a prototype-only state inspector.

The thief walks in cardinal directions only. Its approved north, south, and west Start/Loop/Stop clips play at 12 fps; east reuses the west sequence with horizontal flipping. Arrival is followed by a short beat and a 41-frame directional stealing animation at 12 fps (about 3.42 seconds); east again mirrors west. There is no hidden grace timer: the expanding yellow shape is the reaction clock. If it reaches a full 360° at any point after Send, the thief is caught immediately; if stealing completes first, the attempt succeeds.

The active living-vignette slice uses lightweight sprite performance rather than a full Animator system. Target 01 repeatedly raises the phone, looks at it, lowers it, and waits; awareness switches between 45° and 360° with that action. In both encounter pairs, Target 02 walks west and greets left while Target 03 walks east and mirrors its greeting to the right. The guitarist is temporarily disabled. The thief plays full directional walk and stealing sequences. These performances are prototype-only evidence for deciding which animations deserve production art.

## Exit criteria

After trying all three scenarios, record whether the phone flash, awareness indicator, approach timing, and Abort decision were readable in `NOTES.md`. Delete or absorb this prototype after the interaction has answered the question.

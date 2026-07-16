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

## Bus-stop tutorial scene

> THROWAWAY PROTOTYPE: test whether one stable success followed by one changing situation is enough to teach the full Send / Steal / Abort loop.

Run it with `Tools > Mine Now > Play Bus Stop Tutorial`, or open `Assets/_Project/Prototype/Scenes/TutorialScene.unity` and enter Play Mode.

The scene deliberately uses geometric people over `bus-map-02.png`. Part 1 shows a sign reader scanning up and down with 45° attention, then returning to 360° and leaving. A nearby person takes the same place and supports a complete successful theft. Part 2 brings two people together to greet and chat; after Send, the conversation ends, attention expands, and the tutorial pauses at the halfway point to require Abort.

Review question: are the head direction, 45° / 360° change, successful timing window, and forced Abort moment readable without character art? Record the verdict before this scene is deleted or absorbed into the production tutorial.

## Scene 1 — supermarket

> THROWAWAY PROTOTYPE: test whether three targets that alternate between movement and stationary distraction create readable progression without overcrowding the map.

Run it with `Tools > Mine Now > Play Scene 1 Supermarket`, or open `Assets/_Project/Prototype/Scenes/Scene1Supermarket.unity` and enter Play Mode. The scene lasts 120 seconds. Each secured phone awards one star; one star clears the scene and all three stars represent full mastery.

- Target 1 moves between two fridge positions. At each stop, attention animates from 360° to 45° for 2.4 seconds, followed by a 14-second stationary opportunity; it then becomes alert and moves again.
- Target 2 moves to its first aisle position for 8 seconds. It settles for 2.4 seconds, compares products for a 12-second stationary opportunity, then becomes alert and moves to the next position.
- The checkout opens with one customer paying and two customers visibly queued. Customers advance at 6, 18, and 34 seconds, then leave through the store exit; a new customer enters at 20 seconds and joins the line.
- Target 3 enters at 42 seconds, moves to the register at 55 seconds, settles from 57.6–60 seconds, and has one 18-second checkout opportunity from 60–78 seconds.
- At 70 seconds, Target 1 stops repeating and walks to the checkout queue. At the register, a previously stolen Target 1 discovers the missing phone at 92 seconds and shows a red angry reaction before leaving the store.
- Yellow attention geometry is hidden by default. It appears only while the player has selected or committed to that target, and both 360°→45° and 45°→360° changes animate.
- Every geometric person uses the same body scale. Six unrelated shoppers remain distributed around the supermarket; two patrol short routes while the checkout customers provide additional movement and visual confusion.
- The geometric player approaches at 1.4 world units per second, pauses for 0.3 seconds, and uses the existing 41-frame / 12 fps steal duration (about 3.42 seconds).
- Success and Abort both return the player to a nearby safe anchor. The two repeating targets remain retryable; the checkout target is one chance only.
- `F1` toggles the prototype state inspector. `R` restarts the scene.

Review question: does the opening queue read immediately, do entering and leaving customers make the shop feel active, and is Target 1's missing-phone consequence clear without making the scene too busy?

## Scene 2 — high street moving crowd

> THROWAWAY PROTOTYPE: test whether exposed-phone, narrowed-attention, and behind-approach conditions remain readable while targets and surrounding pedestrians keep moving.

Run it with `Tools > Mine Now > Play Scene 2 High Street`, or open `Assets/_Project/Prototype/Scenes/Scene2HighStreet.unity` and enter Play Mode. The scene lasts 120 seconds. Each secured phone awards one star; one star clears the scene and all three stars represent full mastery.

- The supplied 1672×941 high-street map is presented at 100 pixels per world unit without stretching.
- The upper pedestrian flow travels right-to-left and the lower flow travels left-to-right. Four looping lane walkers, a continuous street performer, two changing audience members, and two cycling food-queue customers provide nine unrelated NPCs without filling the centre at once.
- Target 1 enters the lower flow at 8 seconds with an exposed phone, narrows attention while looking at a shop window from 12–15 seconds, and provides the simplest moving opportunity from 15–35 seconds.
- Target 2 enters the upper flow at 30 seconds with its phone hidden. From 40–47 seconds the phone is held for filming and selection explicitly warns that this is phone snatch, not pickpocketing. The phone moves to an outer pocket at 47 seconds, attention narrows from 49–52 seconds, and the curved-route opportunity remains open from 52–66 seconds.
- Target 3 enters at 60 seconds, joins the active food queue from 68–82 seconds, exposes the phone after buying, leaves the queue while reading a receipt from 84–87 seconds, and provides the busiest lower-flow opportunity from 87–103 seconds.
- A selected target reveals the same yellow awareness geometry as Scene 1. SEND is accepted only during an official 45° window. Once recovery begins, no new SEND is accepted; a committed attempt may finish or Abort until attention reaches a full 360°, when it is caught.
- The thief continuously chases a moving contact point behind the target, then uses the existing 41-frame / 12 fps steal duration before returning to the last safe position.
- Mouse remains the primary input. Prototype keyboard shortcuts are `1`/`2`/`3` to focus a target, `S` to Send, `A` or `Esc` to Abort, `F1` for the state inspector, and `R` to restart.
- `P` toggles a bottom-right debug time scrubber. Its 0:00–2:00 slider seeks to any whole second, while 0:30, 1:00, and 1:30 buttons provide exact checkpoints; `Shift+1` / `F5`, `Shift+2` / `F6`, and `Shift+3` / `F7` mirror those checkpoints from the keyboard. Seeking deterministically rebuilds every target, lane walker, audience member, and food customer at that second; it cancels the current attempt, clears stars, and returns the player to the fixed safe position.

Review question: can players distinguish an exposed pocket phone from a phone held for filming, keep tracking a moving target through a crowd, and notice the instant recovery starts before the awareness shape reaches 360°?

## Exit criteria

After trying all three scenarios, record whether the phone flash, awareness indicator, approach timing, and Abort decision were readable in `NOTES.md`. Delete or absorb this prototype after the interaction has answered the question.

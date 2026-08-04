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

Part 1 begins with two people in a bus-stop queue over `bus-map-02.png`. The first person begins as npc-04's approved north/back anchor with a separate half-exposed tote-bag phone. Clicking her makes the whole visible phone flash pink; Continue then turns her into the 32-frame `reading-bus-info-south` loop for the distraction lesson. She later leaves using a prototype-only four-frame east walk. The player advances through separate 360°→45° distraction and 45°→360° alert-recovery moments. The queued geometric person steps into the same place, reads the sign, and supports the successful Send. The yellow attention area stays hidden until the relevant NPC is selected. Part 2 uses target-backpocket-01 as Target 2 and npc-08 as Friend. Both play authored walking, greeting, and separate low-hand talking loops; Target 2's exposed phone remains a separate rear-pocket attachment driven by per-frame sockets. After Send, the conversation ends and attention expands in real time. The player must Abort before it reaches 360° or retry the practice.

Press `P` to open the prototype-only tutorial moment panel. It shows the current moment and provides `NEXT MOMENT` and `RESTART` controls for review.

Review question: do the queued handoff, static phone highlight, and separately paced distraction/recovery moments teach the two conditions without extra object-clicking? Does the unpaused Abort window feel fair? Record the verdict before this scene is deleted or absorbed into the production tutorial.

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

> THROWAWAY PROTOTYPE: test whether the same two-cue rule—a takeable phone plus narrowed attention—remains readable across moving pedestrians and a stationary social setting.

Run it with `Tools > Mine Now > Play Scene 2 High Street`, or open `Assets/_Project/Prototype/Scenes/Scene2HighStreet.unity` and enter Play Mode. The scene lasts 120 seconds. Each secured phone awards one star; one star clears the scene and all three stars represent full mastery.

- The supplied 1672×941 high-street map is presented at 100 pixels per world unit without stretching.
- The upper pedestrian flow travels right-to-left and the lower flow travels left-to-right. Four looping lane walkers, a continuous street performer, two changing audience members, two cycling food-queue customers, and two shop visitors keep the street alive without filling the centre at once. Target 3 adds one recurring cafe conversation partner.
- Target 1 enters the lower flow at 8 seconds with an exposed phone, narrows attention while looking at a shop window from 12–15 seconds, and provides the simplest moving opportunity from 15–35 seconds.
- Target 2 enters the upper flow at 30 seconds with its phone hidden. From 40–47 seconds the phone is held for filming and selection explicitly warns that this is phone snatch, not pickpocketing. The phone moves to an outer pocket at 47 seconds, attention narrows from 49–52 seconds, and the curved-route opportunity remains open from 52–66 seconds.
- Target 3's conversation partner arrives at the outdoor cafe table from 66–72 seconds. Target 3 enters at 72 seconds, sits at 80 seconds, places the phone visibly on the table, and becomes fully distracted by conversation at 84 seconds. The stationary tabletop opportunity remains open until 103 seconds; attention then recovers, and an unsuccessful target picks up the phone before leaving at 116 seconds.
- A selected target reveals the same yellow awareness geometry as Scene 1. The player may commit SEND while inspecting any active person, but success is evaluated only when the theft completes: the phone must still be takeable and attention must still be fully narrowed. A committed attempt may finish or Abort while attention returns; finishing after it reaches 360° is caught.
- For Targets 1 and 2, the thief continuously follows an approach point near the moving target. For Target 3, the approach resolves at the lower edge of the cafe table and the phone is removed from the tabletop at success. All three retain the existing 41-frame / 12 fps steal duration before the thief returns to the last safe position. Approach direction is staging, not a third success condition.
- Mouse remains the primary input. Prototype keyboard shortcuts are `1`/`2`/`3` to focus a target, `S` to Send, `A` or `Esc` to Abort, `F1` for the state inspector, and `R` to restart.
- `P` toggles a bottom-right debug time scrubber. Its 0:00–2:00 slider seeks to any whole second, while its buttons retain the generic 0:30, 1:00, and 1:30 checkpoints. For direct opportunity testing, `Shift+1` / `F5`, `Shift+2` / `F6`, and `Shift+3` / `F7` seek to the three window starts at 15, 52, and 84 seconds. Seeking deterministically rebuilds every target, lane walker, audience member, food customer, and cafe participant at that second; it cancels the current attempt, clears stars, and returns the player to the fixed safe position.

Review question: can players distinguish a takeable pocket or tabletop phone from a phone held for filming, transfer the same two-cue rule from moving targets to a seated conversation, and notice recovery before the awareness shape reaches 360°?

## Scene 3 — bus stop teamwork

> THROWAWAY PROTOTYPE: test whether the player still recognises the complete risk cue when an accomplice creates the distraction but does not reveal the answer.

Run it with `Tools > Mine Now > Play Scene 3 Bus Stop`, or open `Assets/_Project/Prototype/Scenes/Scene3BusStop.unity` and enter Play Mode. The scene lasts 120 seconds. Only the accomplice is labelled; every affected civilian remains an unlabelled candidate that the player may inspect.

- The opening pauses play and identifies the single persistent accomplice. The rule remains exactly two conditions: an exposed pocket phone together with 45° attention.
- From 3–8 seconds, the accomplice chats with a warm-up decoy whose attention narrows but whose phone remains hidden. The decoy then recovers, walks away, and exits at 14 seconds instead of disappearing.
- Event 1 begins at 8 seconds. The accomplice asks two people for directions; both become distracted, but only one has an exposed phone. The valid window is 15–32 seconds.
- Event 2 begins at 30 seconds. The accomplice starts an over-friendly conversation with three people and all three become distracted. The target keeps an exposed phone, one person visibly secures an exposed phone before answering, and one has no exposed phone. No civilian holds a phone in hand in Scene 3. The valid window is 42–59 seconds.
- Event 3 forms a boarding queue from 55 seconds. A geometric bus arrives from 68–72 seconds and the accomplice delays boarding while looking for a ticket. The queue again mixes exposed-but-alert and distracted-without-phone candidates around the one valid two-cue target. The valid window is 75–91 seconds.
- Rear access is staging only and is not a third success condition. The same Send, approach, steal, Abort, retreat, and one-phone-per-star loop is retained. `F5`, `F6`, and `F7` seek to 15, 42, and 75 seconds; `R` restarts.
- Six looping ambient pedestrians keep the bus-stop space populated without adding new success conditions.

Review question: does the accomplice guide attention toward an event without becoming an answer marker, and can the player consistently compare only phone exposure and distraction?

## Scene 4 — phone snatching

> THROWAWAY PROTOTYPE: test whether one two-cue snatch rule remains readable across a broad two-sided street when either a rider or runner performs the approach.

Run it with `Tools > Mine Now > Play Scene 4 Phone Snatch`, or open `Assets/_Project/Prototype/Scenes/Scene4PhoneSnatch.unity` and enter Play Mode. The authored geometry flow completes in 90 seconds, with a 120-second safety ceiling. One successful main-victim contact is available per segment and awards one star.

- A generated 16:9 map places a broad road across the centre, open pavements on both sides, upper shopfronts at the far edge, and true top-down rooftops along the lower edge. The rider has only two movement speeds: camera-safe patrol speed and a 1.5× snatch speed used for intercept/escape. It keeps patrolling through Segment 2 and moves into a short lower-left patrol for the incident; the runner and ordinary pedestrians use the shared normal walk speed.
- A short `RIDER & RUNNER` opening card introduces direct hand snatching without repeating the two-cue answer. `SNATCH PHONE` automatically dispatches the segment's rider or runner, so operative choice is not a player condition.
- Three local segment clocks replace the old fixed global schedule: stationary kerbside (19s), moving kerbside with recovery, trip aftermath, and a second window (38s), and stationary inland with a traffic incident and second window (25s), separated by two four-second active cast handoffs. The player-visible clock and retained `P` scrubber count down the authored 90 seconds; the 120-second value is only an internal safety ceiling.
- Segment 1 has no deliberate single-cue decoys and caps civilians at four. Segments 2 and 3 reuse the same two progressive decoy identities, with caps of six and seven. Three fixed ordinary walkers recur across the whole street and are never culled merely because a scenario actor entered; only the three main targets must have distinct identities. Except for the stolen-phone target while chasing, all non-rider pedestrians share one walk speed. Except for the rider and traffic props, every authored and runtime route uses cardinal legs.
- Contact transfers the phone immediately and permanently suppresses every phone renderer on the secured target. Target 1 cries briefly in place and walks off to the left. Target 2 chases the rider, is tripped by the lower-pavement accomplice, stays down for five seconds, gets up, and walks away; the rider cannot return before that departure completes. Target 3's chase is stopped by the upper-route accomplice.
- Segments 2 and 3 each present a full five-second genuinely actionable first phone window after a visible 2.4-second yellow-area narrowing. The operative never pauses artificially: an early command can physically reach contact and succeed, while a late command remains in motion as attention expands over 2.4 seconds and stays restored during the six-second Abort event. The later window remains available after a correct Abort or patient observation.
- Segment 3 adds a geometry-only traffic collision beginning immediately on segment entry and impacting at local 3s. One car approaches from the left in the UK eastbound lane while the other approaches from the right in the westbound lane; the first car swerves out of its lane and they collide clear of the rider's lower-left patrol. Target 3 and both recurring decoys are already strolling nearby, then step toward the crash. Target 3 exposes the phone after becoming distracted; the phone-alert decoy later films while looking up, and the no-phone decoy remains a single-cue witness. No new civilian identity or production art was added.
- `F5`, `F6`, and `F7` seek to authored checkpoints at 8, 29.5, and 70.5 seconds. The latter two land at the start of the genuinely actionable first windows. `P` retains the shared scrubber, `S` commits, `A` aborts, and `R` is the debug restart. Normal completion holds on `INTERVENTION COMPLETE / FINISH`.
- Run `Tools > Mine Now > Validate Scene 4 Geometry Gate` for deterministic contact, scenario-data, flow, Abort, one-final-resolution, rider-speed, traffic-clearance, and frame-stepped physical reachability checks before the manual Play Mode gate.

Review question: does the larger observation field make cue recognition less obvious without making rider/runner travel or post-snatch outcomes confusing?

## Reusable timeline debug module

`PrototypeTimelineDebugModule` owns the prototype time scrubber. Add it to a prototype Canvas, call `Initialize(canvas, duration, seekCallback)`, and update it with `SetTime`. The module listens for `P` itself, starts hidden, provides a whole-second slider, and derives its three jump buttons from the scene duration. Scenes 3 and 4 now use this shared component.

## Exit criteria

After trying the prototype scenes, record whether the phone cue, awareness indicator, approach timing, and Abort decision were readable in `NOTES.md`. Delete or absorb this prototype after the interaction has answered the question.

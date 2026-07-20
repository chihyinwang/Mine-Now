# Prototype verdict

Question: Can the player identify and continuously monitor the two-condition risk window?

Verdict: _Not evaluated yet._

Record observations about:

- Phone flash readability
- 360° alert circle versus 45° attention sector
- Six-second approach plus two-second stealing timing
- Whether the short arrival beat and reach sprite clearly communicate when stealing begins
- Whether the 2.4-second 45°→360° expansion reads as the entire reaction window
- Whether direct target switching, Cancel, and empty-ground unselect feel predictable
- Whether seven selectable NPCs are readable at the current map scale
- Whether the A/B/C tutorial teaches exposed-only, valid Send, and changing conditions without feeling over-explained
- Whether ambient walkers make the public space feel active without distracting from the selected target
- Whether the cleaned 31-frame Start/Loop/Stop walk performance feels materially more alive than the two-frame ambient walkers
- Whether the friend gesture → departure → Target C body turn makes awareness recovery readable before watching the yellow shape
- Whether two-frame cardinal walking is enough for the prototype or needs authored 3–4 frame cycles
- Whether condition changes are noticed without reading the F1 panel
- Whether Abort feels like an informed update rather than a failure

## Bus-stop tutorial revision

Question: Can one NPC click reveal the phone cue first and the yellow attention area second, with no clickable phone or sign?

Verdict: _Not evaluated with players yet._

Record observations about:

- Whether the 3.5-second welcome has enough time to land before the target-selection prompt appears
- Whether the static selected-phone highlight is clear without pulsing or asking the player to click the phone
- Whether npc-04 matches the scene scale and her separately rendered phone reads as half-exposed at the tote-bag opening
- Whether npc-04's 32-frame bus-information loop makes the 360°→45° distraction transition easier to understand
- Whether beginning from npc-04's back makes the tote phone easier to read before she turns left
- Whether the full-phone pink flash is visible enough without using a scale pulse
- Whether the prototype-only four-frame east walk feels acceptable for the short exit, or needs the production Grok walk pipeline
- Whether hiding the yellow area until NPC selection makes the inspection rule obvious
- Whether Continue appearing at 45° gives the distraction moment enough time to land
- Whether the separate 45°→360° recovery moment clearly warns the player not to steal
- Whether the recovery wedge expanding from the left preserves visual continuity
- Whether the second person reads as waiting in line, then naturally taking the first person's place
- Whether the 2.25-second greeting is long enough to read without dragging
- Whether the `P` moment panel makes iteration faster without covering important UI
- Whether the warmer guide copy feels conversational without slowing the tutorial down
- Whether the live, unpaused Abort window is readable and fair
- Whether Retry returns to the Abort practice quickly enough after a missed input

## Scene 1 supermarket verdict

Question: Do three targets that move, settle, become distracted, recover alertness, and move again produce a readable first level alongside a delayed one-time queue opportunity?

Verdict: _Not evaluated yet._

Record observations about:

- Whether one shared body scale keeps the phone, head direction, and awareness shape readable across targets, player, queue customers, and ambient shoppers
- Whether the opening three-person checkout line reads as a queue without relying on its text labels
- Whether customers entering, advancing through checkout, and leaving make the supermarket feel active without hiding the targets
- Whether awareness appearing only after selection makes inspection feel intentional
- Whether the moving → settling → distracted → alert → moving loop reads without explanation
- Whether the animated 360°→45° transition clearly communicates that the opportunity is not ready yet
- Whether Target 1's 14-second and Target 2's 12-second stationary windows allow enough approach time
- Whether Target 3 appearing at 42 seconds and opening from 60–78 seconds is noticeable
- Whether Target 1 leaving for checkout at 70 seconds removes the target at a fair, understandable moment
- Whether Target 1's red angry reaction at 92 seconds clearly communicates the delayed consequence of a stolen phone
- Whether returning to a nearby safe anchor removes dead travel without feeling like teleportation
- Whether one phone = one star and one star clears the scene are immediately understood

## Scene 2 high-street verdict

Question: Can players identify an exposed phone, fully narrowed attention, and a safe approach from behind while targets and unrelated pedestrians remain in motion?

Verdict: _Not evaluated with players yet._

Implementation smoke test:

- The full 120-second timeline ran in Play Mode with all three targets entering, changing phone/attention state, and leaving at their authored times.
- Target 1 completed a live Send → moving approach → steal → retreat flow and awarded one star.
- Selecting Target 2 while filming displayed the explicit `This is phone snatch, not a pickpocket opportunity.` warning and did not permit a valid Send.
- Recovery and alert phases reject new Send attempts; committed attempts continue to use the expanding 45°→360° attention shape as their reaction clock.
- The `P` debug scrubber can seek to arbitrary whole seconds or the 0:30 / 1:00 / 1:30 checkpoints. Background flow walkers were converted to absolute-time positioning so forward and backward seeks reconstruct the same crowd layout.

Record observations about:

- Whether shop-window distraction is readable as the simplest moving opportunity
- Whether the held-phone warning distinguishes phone snatch from pickpocketing without extra explanation
- Whether Target 2's curved path remains trackable near the performer and audience
- Whether the two food customers visibly block Target 3 while it is queued
- Whether Target 3's receipt-reading transition is noticeable among lower-flow pedestrians
- Whether nine unrelated NPCs make the street feel active without putting more than about six people in the centre at once
- Whether the exact start of 45°→360° recovery is enough to stop new Send decisions
- Whether following a moving contact point from behind feels deliberate rather than homing unnaturally

## Scene 3 bus-stop teamwork verdict

Question: Can the player use an accomplice-created distraction as a prompt to inspect several people while still applying only exposed phone + 45° attention?

Verdict: _Not evaluated with players yet._

Record observations about:

- Whether the paused introduction makes the accomplice's role clear without over-explaining the solution
- Whether the warm-up decoy teaches that narrowed attention alone is insufficient
- Whether the two-person directions event makes the exposed-phone comparison readable
- Whether the three-person conversation clearly shows all participants becoming distracted while one first secures the exposed phone
- Whether the opening decoy's recovery and walk off-screen remove the previous disappearing-NPC impression
- Whether the bus arrival and ticket delay create tension without hiding the final opportunity
- Whether the queue teaches the same two conditions without implying rear access is a third rule
- Whether one persistent marked accomplice feels sufficient across all three events
- Whether the 15–32, 42–59, and 75–91 second windows leave enough travel and steal time
- Whether the reusable `P` scrubber is useful without covering important candidates

## Scene 4 phone-snatch verdict

Question: Does one phone-in-hand + 45° rule remain coherent across a broad street when kerbside targets use a rider and an inland target uses a runner?

Verdict: _Not evaluated with players yet._

Record observations about:

- Whether the rider reads as patrolling the road rather than circling a target
- Whether the runner is visually distinct from the rider without adding another decision rule
- Whether the stationary 12–30 second window is understandable without an interactive tutorial
- Whether targets, distracted-without-phone decoys, alert pedestrians, and ambient walkers are distributed widely enough across both pavements
- Whether the lower-edge rooftops now read as a true overhead view
- Whether the moving 39–57 second window remains fair
- Whether immediate contact → snatch feels distinct from the 3.42-second pickpocket action
- Whether Abort remains meaningful while the phone is being put away
- Whether crying, blocked pursuit, and tripped pursuit communicate three understandable consequences
- Whether the always-visible trip accomplice reads as waiting in position rather than spawning only after the chase

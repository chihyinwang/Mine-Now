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

Question: Can players identify a takeable phone plus fully narrowed attention across moving targets and a seated cafe conversation?

Verdict: _Not evaluated with players yet._

Implementation smoke test:

- The full 120-second timeline ran in Play Mode with all three targets entering, changing phone/attention state, and leaving at their authored times.
- Target 1 completed a live Send → moving approach → steal → retreat flow and awarded one star.
- Selecting Target 2 while filming displayed the explicit `This is phone snatch, not a pickpocket opportunity.` warning and did not permit a valid Send.
- Send may be committed while inspecting any active person; the result is evaluated when the theft completes. Committed attempts use the expanding 45°→360° attention shape as their reaction clock and can still be aborted.
- The `P` debug scrubber can seek to arbitrary whole seconds or the 0:30 / 1:00 / 1:30 checkpoints. `F5`, `F6`, and `F7` jump directly to the three opportunity starts at 15, 52, and 84 seconds. Background flow walkers use absolute-time positioning so forward and backward seeks reconstruct the same crowd layout.

Record observations about:

- Whether shop-window distraction is readable as the simplest moving opportunity
- Whether the held-phone warning distinguishes phone snatch from pickpocketing without extra explanation
- Whether Target 2's curved path remains trackable near the performer and audience
- Whether Target 3 and the conversation partner read as seated once the table overlaps their lower bodies
- Whether the tabletop phone remains visibly associated with Target 3 without becoming a separate click target
- Whether the cafe conversation transfers the same two-cue rule without being mistaken for a third approach-direction rule
- Whether the unrelated NPC cast makes the street feel active without putting more than about six people in the centre at once
- Whether the exact start of 45°→360° recovery is enough to stop new Send decisions
- Whether following a moving contact point for Targets 1 and 2 feels deliberate rather than homing unnaturally
- Whether Target 3's thief route clearly terminates at the table edge and removes the phone from the tabletop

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

Implementation smoke test (2026-08-02):

- `Tools > Mine Now > Validate Scene 4 Geometry Gate` passed contact outcomes, scenario data, local flow, Abort eligibility, one-final-resolution, and 82-second early-completion checks.
- The opening showed `RIDER & RUNNER`, the exact direct-snatch body copy, and `START`; no tutorial instruction bar remained after Start.
- `F5`, `F6`, and `F7` reconstructed all three local segments. The inspected Segment 1 and Segment 2 checkpoints held their four- and six-civilian caps, and the focus card exposed only `SNATCH PHONE / CANCEL`, not operative type.
- The retained `P` scrubber remained usable. The initial passive smoke exposed a display mismatch: authored completion occurred at 01:22 while the obsolete 120-second HUD still showed 00:38. `INTERVENTION COMPLETE / FINISH` opened and FINISH kept the page visible; the continuity refinement below corrects the displayed duration.
- Runtime and editor assemblies compiled with zero warnings and zero errors. The timed `GOOD ABORT` visual journey still needs a hands-on Gate 1 pass because UI automation could not reliably fit multiple inputs inside the three-second recovery beat.

Geometry pacing revision (2026-08-03, superseded by the natural-approach correction below):

- The 82-second total now uses 18s / 29s / 27s local segments and two active four-second cast handoffs.
- Only the three targets are unique. The same two single-cue decoys return in Segments 2 and 3, and four ambient pedestrians recur across the complete scene.
- Both Segment 2 and Segment 3 now contain an apparent first window, attention return, staged pre-contact hold, 1.5-second Abort response beat, reset, and later valid window. Segment 2 uses self-recovery; Segment 3 aligns recovery with the alert-phone pedestrian passing close to the target.
- Runtime and editor assemblies compile with zero warnings and zero errors after the revision. The revised pure Geometry Gate passes both Abort branches, recurring-cast/transition checks, Segment 3 passer alignment, and 82-second completion. Hands-on Play Mode remains pending because Unity opened a new Editor Software Terms dialog that requires the user to accept personally.

Segment 3 continuity refinement (2026-08-03, superseded by the traffic-incident correction below):

- The HUD and retained `P` scrubber now expose the authored 82-second duration rather than the internal 120-second safety ceiling, so the third opportunity no longer appears to leave forty unused seconds.
- Segment 3 now hands the alert-phone passer interruption into a close conversation with the existing recurring no-phone pedestrian. The target pockets the phone while listening; the conversation partner then leaves and reveals the final eight-second window. No extra NPC identity was added.
- Runtime and editor assemblies still compile with zero warnings and zero errors. The deterministic Geometry Gate now also validates the close no-phone conversation handoff and passes.

Natural-approach and aftermath correction (2026-08-03):

- Reproduced the reported Segment 2/3 stall in the deterministic gate: the first valid window armed a policy that deliberately held the operative short of contact. Removed that policy. Both first windows are now genuinely actionable; early contact may succeed, while late contact naturally crosses into a six-second attention-recovery event and requires Abort without pausing movement.
- Segment 3 replaces the short passer/conversation beat with a geometry traffic collision synchronised to attention recovery. The existing two recurring decoys gather as witnesses and disperse before the later window. No new NPC identity or production art was added.
- Secured targets now suppress carried, exposed, and attached-phone visuals every frame. Target 1 cries and exits left. Target 2 chases, is tripped, remains down for five seconds, gets up, and exits; the rider's return is gated on that completed aftermath. Target 3 is blocked on the upper route.
- The authored display timeline is now 90 seconds: 19s / 38s / 25s plus two four-second transitions. Runtime and editor assemblies compile with zero warnings and zero errors, and the revised deterministic Geometry Gate passes first-window truth, six-second Abort recovery, incident synchronisation, five-second trip hold, rider-return ordering, one-final-resolution, and completion checks.
- Hands-on Play Mode verification remains pending because Unity is showing the June 2026 Editor Software Terms dialog, which the user must accept personally.

Traffic, continuity, and cardinal-route correction (2026-08-03):

- Reproduced the Segment 3 semantic mismatch in the deterministic gate: the traffic impact had been authored at the end of the first window, so it restored attention instead of causing the promised distraction. The final correction moves impact to local 3s, gives the yellow area 2.4 seconds to narrow, then preserves a full five-second phone-in-hand window. Attention recovers for six seconds for the natural Abort test before the later window.
- The two recurring witnesses approach and leave on cardinal route legs. At impact both watch without phones while Target 3 begins narrowing attention; after the delay, Target 3 exposes the valid phone and the phone-alert witness films while attention returns. All civilian, runner, blocker, and aftermath movement is constrained to four directions; only the stolen-phone chase, rider, and traffic props use their explicitly authored exceptions.
- The rider's in-frame patrol limits remain separate from its off-screen escape endpoints. The final correction removes both rendezvous/standby waits: all ordinary rider movement uses patrol speed, intercept/escape uses exactly 1.5× patrol speed, and Segment 3 keeps a lower-left loop clear of traffic.
- Three recurring ambient identities are fixed for the full scene. The previous live-cap eviction path was removed, so a newly active target or decoy cannot switch off an on-screen passer. Ambient walkers and outgoing scenario actors retire only beyond the map edge; the lower accomplice leaves after its trip/block role instead of returning to standby.
- The collision uses UK left-side traffic geometry: an eastbound car enters from the left in the upper lane, a westbound car enters from the right in the lower lane, and the eastbound car swerves into the lower lane. A regression check samples the approach to ensure neither car overlaps either endpoint of the rider's lower-left patrol.
- Corrected the runtime aftermath definitions to match the authored outcomes: Target 2 is tripped, remains down for five seconds, then exits before the rider returns; Target 3 is blocked. Runtime and editor assemblies compile with zero warnings and zero errors, and the deterministic Geometry Gate passes the added cardinal movement, crowd stability, off-screen retirement, traffic direction, rider-clearance, impact-distraction, and aftermath-alignment checks.
- A targeted Play Mode regression using the existing `P` scrubber passed the reported remaining-time continuity checkpoints and opposing-car geometry. The later timing correction enlarged both first windows and added frame-stepped physical-reachability checks; a fresh hands-on F6/F7 contact pass remains part of the user playtest because computer-control capture latency is not a fair timing instrument. The full timed Abort, aftermath, completion, and first-human-learning walkthroughs also remain for Gate 1.

Two-speed rider, gradual attention, and natural-witness correction (2026-08-03):

- Removed the transition rendezvous that made the rider wait around 1:07 and the incident standby that made it run to a point around 0:30. Every non-snatch rider movement now uses the 2.25 patrol speed; intercept and phone-carrying escape use exactly 1.5× that speed. During the incident the rider continuously patrols a short lower-left loop clear of both traffic lanes.
- The 1:07–1:03 gap now retains the outgoing/incoming segment cast plus recurring pedestrians. The lower accomplice walks off after tripping Target 2 (or during the outgoing Segment 2 handoff if unused) instead of returning to standby.
- All ordinary pedestrians, scenario candidates, the runner's patrol, blockers, and aftermath departures share one normal walk speed. Only the stolen-phone target's readable chase is faster. The crash witnesses are present before impact, approach on cardinal one- to two-step legs, and delay phone use until after impact rather than rushing in from off-screen.
- Yellow attention geometry now uses the existing 2.4-second expansion and contraction in both directions. Segment 2 and Segment 3 each preserve a full five seconds of valid phone-plus-narrowed overlap after contraction, followed by six seconds of natural attention recovery for Abort.
- The deterministic gate now simulates operative movement in 1/120-second steps and proves that every authored first and second target window can reach physical contact before closing. It also locks the rider's two-speed ratio. Assembly-CSharp remains at zero warnings and zero errors, and the complete deterministic Geometry Gate passes.
- A targeted `P` scrubber walkthrough visually passed the reported 1:07–1:03 and 0:29–0:25 continuity ranges plus the pre-positioned-witness, opposing-traffic, impact, and gradual-narrowing sequence. Hands-on timed contact/Abort, the three complete aftermaths, completion hold, and the first human learning playtest remain for Gate 1.

Record observations about:

- Whether the rider reads as patrolling the road rather than circling a target
- Whether the runner is visually distinct from the rider without adding another decision rule
- Whether Segment 1's stationary eight-second window is understandable without an interactive tutorial or deliberate single-cue decoys
- Whether the 4 / 6 / 7 civilian caps preserve target, decoy, and ambient-walker readability across both pavements
- Whether reusing two decoys and three ambient pedestrians makes the street coherent without feeling repetitive
- Whether the lower-edge rooftops now read as a true overhead view
- Whether Segment 2's moving first window, self-recovery, Abort beat, reset, and second eight-second window remain fair
- Whether Segment 3's approaching cars → impact → gathering witnesses → dispersal → later-window chain creates enough activity without obscuring the Abort beat
- Whether immediate contact → snatch feels distinct from the 3.42-second pickpocket action
- Whether `GOOD ABORT` is noticed and the preserved second window feels intentional rather than a retry
- Whether Target 1's cry-and-left-exit, Target 2's chase → trip → five-second recovery → exit, and Target 3's blocked pursuit communicate three understandable consequences
- Whether the always-visible trip accomplice reads as waiting in position rather than spawning only after the chase
- Whether outgoing and incoming cast overlap makes the authored 90-second completion feel continuous rather than event-like
- Whether `INTERVENTION COMPLETE / FINISH` clearly holds for researcher handoff

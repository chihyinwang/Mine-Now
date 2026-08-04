# Mine Now Prototype

This context defines the project-specific language shared by the playable phone-theft scenes and their reusable presentation modules.

## Focus interaction

**Focus action card**:
The world-anchored card shown for the selected person, containing the scene's primary theft action together with Cancel or Abort.
_Avoid_: Action popup, steal box

**Focus-card target**:
A selectable person that supplies the visual bounds and preferred screen side used to anchor the focus action card.
_Avoid_: Card owner, UI target

**Focus-card side**:
The screen-relative North, South, East, or West side retained by the focus action card for one selection; Auto chooses one side when that selection begins.
_Avoid_: Character direction, facing direction

## Scene 4 choreography

**Scene 4 scenario**:
The Scene 4-only authored definition of its cast and time-indexed candidate choreography: appearance windows, positions, two-cue stages, decoy cues, and departure times. The scene controller evaluates this definition and applies the resulting world state.
_Avoid_: Generic timeline, cross-scene scenario framework

## Prototype inspection

**Timeline debug module**:
The reusable prototype-only panel shared by Scenes 1–4. It owns the timeline
slider, elapsed/duration display, requested playback speed, Slow / Play /
Pause / Fast controls, and the `P` visibility shortcut. Each scene supplies a
deterministic seek Adapter and a scene-aware playback Adapter; intro, summary,
scenario reconstruction, and actor-label policy remain owned by that scene.
_Avoid_: Debug scenario driver, generic scene timeline

## Map navigation

**No-go map**:
The named, axis-aligned areas actors must not enter, together with the shared spatial rules for actor footprint, clearance, segment crossing, and nearest exit. Each scene authors its own no-go zones; scene-specific route policy remains outside the no-go map.
_Avoid_: Navigation mesh, scene route planner

**No-go zone**:
One named rectangular area within a no-go map, authored in world coordinates before actor footprint and clearance are applied.
_Avoid_: Collider, waypoint

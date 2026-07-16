# NPC Wander Bus Map

Open `Scenes/NpcWanderBusMap.unity` and enter Play Mode.

The scene creates the supplied bus map at runtime and spawns 11 distinct character identities from the existing prototype resources. Each character repeatedly waits, chooses a short cardinal move, walks at a constant personal speed, and waits again.

Movement is constrained to the pavement. Inflated obstacle bounds prevent routes through the bus shelter, building frontage, planter, and bench. Characters with horizontal-only or vertical-only source art are limited to the directions their sprites support; complete directional characters can choose all four directions.

The tutorial scene remains the first Build Settings scene. `NpcWanderBusMap` is registered as the second enabled scene so the existing startup flow is unchanged.

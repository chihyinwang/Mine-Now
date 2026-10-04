![Mine Now — ’Cause you looked away.](docs/images/mine-now-banner.jpg)

# Mine Now

A pixel art stealth game about reading attention and choosing the moment to steal a phone. You choose the target and timing; your crew handles the theft.

**[Play in your browser](https://jinwang.itch.io/mine-now) · [Watch the trailer](#watch-the-trailer) · [Key design decisions](#key-design-decisions)**

Four London-inspired locations, twelve theft situations and a guided tutorial.

## Watch the trailer

[![Watch the Mine Now trailer](docs/images/trailer-poster.jpg)](https://youtu.be/hEQCqffEqfE)

49 seconds · [Watch on YouTube](https://youtu.be/hEQCqffEqfE)

## Read the moment

Select a person and look for two conditions: an **exposed phone** and a **distracted target**. Watch the yellow attention cue, then commit to the theft or use Abort while your thief approaches.

[![High Street close-up: an orange selection frame and Steal Phone / Cancel card beside a target, with a yellow attention cue pointing toward the performer.](docs/images/interaction-still.png)](docs/images/high-street.jpg)

*A street performer holds the target’s attention. [View the full screenshot](docs/images/high-street.jpg).*

## Key design decisions

### Keeping the tension

[![Separate actual tutorial examples show the yellow attention cue and the option to Abort during an active attempt.](docs/images/keeping-tension.jpg)](docs/images/keeping-tension.jpg)

NPCs can be distracted in different ways, such as scrolling on their phone or talking to someone. I used a shared attention cue so players can read these situations without having to learn every animation.

I wanted to keep the tension going after the player sends the thief. The situation can still change during the attempt, so players need to keep watching and use Abort in time if the opportunity disappears.

### Explaining missed opportunities

[![The Job Report explains a missed supermarket opportunity with phone and attention annotations beside a short causal explanation.](docs/images/job-report.jpg)](docs/images/job-report.jpg)

*An authored scenario snapshot illustrates the opportunity; the report does not replay the player’s attempt.*

Playtest participants wanted to know which opportunities they had missed. I added Job Reports showing both secured and missed opportunities, with annotated scenes and short explanations connecting phone exposure, attention and the theft. Players can review the situations they missed without replaying the scene.

<details>
<summary>Run locally in Unity</summary>

Use **Unity 6000.3.6f1**, as recorded in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).

1. Clone the `Prototype` branch:

   ```sh
   git clone --branch Prototype https://github.com/chihyinwang/Mine-Now.git
   ```

2. Add the cloned `Mine-Now` folder in Unity Hub and open it with the matching editor version. Allow the project assets and packages to finish importing.
3. Choose **Tools → Mine Now → Play Full Game**, or open [MainMenu.unity](Assets/_Project/Prototype/Scenes/MainMenu.unity) and enter Play Mode.

The main menu starts the guided tutorial, followed by the four gameplay scenes and ending.

</details>

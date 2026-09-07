[![Mine Now — Grab the phone. Before they notice. Watch the trailer.](docs/images/mine-now-banner.jpg)](https://youtu.be/hEQCqffEqfE)

**[Watch the trailer](https://youtu.be/hEQCqffEqfE) · [Play in your browser](https://jinwang.itch.io/mine-now)**

# Mine Now

Take charge of a crew of pickpockets in **Mine Now**, a pixel art stealth game about finding the right moment to make someone else's phone yours. Work the crowd with a range of theft techniques, from discreet pickpocketing to fast snatches on two wheels. Every opportunity lasts only as long as your target stays distracted, so you'll need to judge when to go for the phone and when to pull your crew out.

## In the game

- **Four locations inspired by London:** a supermarket, a high street, a bus stop and a city street.
- **Twelve theft situations** with different targets, crowd movements and opportunities.
- **A range of techniques:** pocket theft, newspaper cover, accomplice distractions and snatches by riders and runners.
- **A guided tutorial** introducing phone exposure, distraction and the risk of getting caught.
- **Job Reports** showing secured phones, missed opportunities and the outcome of your decisions.

## How to play

[Launch the browser version on itch.io.](https://jinwang.itch.io/mine-now)

Use the mouse to select people and operate the on-screen actions. You choose the target and timing; your crew handles the approach and theft.

A successful opportunity needs both an **exposed phone** and a **distracted target**. Watch the selected target's yellow awareness indicator: as their attention returns, it opens wider. Commit to the theft when the moment is right, or use **Abort** before the circle opens fully and your thief gets caught.

## Run locally in Unity

This branch contains the playable Unity prototype. Use **Unity 6000.3.6f1**, as recorded in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).

1. Clone the `Prototype` branch:

   ```sh
   git clone --branch Prototype https://github.com/chihyinwang/Mine-Now.git
   ```

2. Add the cloned `Mine-Now` folder in Unity Hub and open it with the matching editor version. Allow the project assets and packages to finish importing.
3. In Unity, choose **Tools → Mine Now → Play Full Game**. Alternatively, open [MainMenu.unity](Assets/_Project/Prototype/Scenes/MainMenu.unity) and enter Play Mode.

The main menu starts the guided tutorial, followed by the four gameplay scenes and ending.

# Traffic Learning Game

A 3D driving simulator made with Unity 6 to help players practice Thai road signs, road markings, and safer driving. The city map is inspired by Pracha Uthit Road near King Mongkut's University of Technology Thonburi (KMUTT).

## Features

- Drive through a city environment with traffic lights, speed limits, road signs, and pedestrians.
- Earn points for safe driving and lose points for traffic violations.
- Collect clock items to add time and drive pickups to gain a temporary speed boost.
- Explore a more detailed roadside environment with pedestrians and street scenery.
- Review the project poster: [Traffic Learning Game.pdf](Traffic%20Learning%20Game.pdf).

## Controls

| Key | Action |
| --- | --- |
| W / A / S / D | Drive and steer |
| Space | Brake |
| Q / E | Use the left or right turn signal |
| Esc | Pause the game |

## Rules and scoring

Start with 1,000 points. Reach at least 800 points to pass. Current penalties are 100 points for running a red light, 50 for speeding, 200 for hitting a pedestrian, and 150 for hitting another car. Safe driving earns a 25-point bonus every 30 seconds. The timer starts at 120 seconds, clock pickups add 20 seconds, and a speed boost lasts 8 seconds. These values can be adjusted in the Unity Inspector.

## Open the project

1. Install Unity Hub and Unity Editor **6000.0.59f2** (Unity 6).
2. In Unity Hub, choose **Add** and select this repository folder.
3. Open `Assets/Scenes/_Maimenu.unity` to start from the main menu. The project also includes `manual_gamestart` and `game2` scenes.
4. Let Unity import the project assets, then press **Play**.

The Unity build output and generated cache folders are not included. Open the project in Unity to create a local build.

## Credits

Course project by Baobussakorn Chareontham, Piamsiri Kasemsomjai, Natdanai Changkan, and Puthimeth Boonpom (R19). The poster credits Visual Studio, Unity 6, and Procreate. Third-party art and audio assets remain subject to their original creators' licenses.

## Project information

- Engine: Unity 6 (6000.0.59f2)
- Genre: Educational driving simulator
- Setting inspiration: Pracha Uthit Road, KMUTT, Thailand
- License: Not specified. Please contact the project team before reusing the project or its assets.

# Traffic Learning Game

A 3D driving simulator made with Unity 6 to help players practice Thai road signs, road markings, and safer driving. The city map is inspired by Pracha Uthit Road near King Mongkut's University of Technology Thonburi (KMUTT).

## Features

- **Traffic awareness:** drive through a city map with signalized intersections, speed limit zones, Thai road signs, road markings, AI vehicles, and pedestrian crossings.
- **Score challenge:** begin with 1,000 points and reach the 800-point passing score while avoiding violations.
- **Safe driving streaks:** earn 25 points for every 30 seconds without a traffic penalty. A penalty resets the streak.
- **Collectible items:** clock pickups add 20 seconds. Turbo pickups increase engine torque by 1.5× for 8 seconds.
- **Driving feedback:** see traffic warnings, score feedback, and a speed display while driving.
- **City details:** roadside pedestrians and street scenery make the route feel more active.
- **Main menu and manual:** review the in-game instructions before starting a drive.
- Review the project poster: [Traffic Learning Game.pdf](Traffic%20Learning%20Game.pdf).

## Controls

| Key | Action |
| --- | --- |
| W / A / S / D or arrow keys | Accelerate, reverse, and steer |
| Space | Brake |
| Q / E | Use the left or right turn signal |
| Esc | Pause the game |

## Rules and scoring

| Event | Score or time effect |
| --- | --- |
| Starting score | 1,000 points |
| Pass requirement | At least 800 points |
| Run a red light | −100 points |
| Exceed the posted speed limit | −50 points |
| Hit a pedestrian | −200 points |
| Hit an AI car | −150 points |
| Drive without a penalty | +25 points every 30 seconds |
| Starting time | 120 seconds |
| Collect a clock | +20 seconds |
| Collect a turbo | 1.5× engine torque for 8 seconds |

Penalty amounts, starting time, and pickup effects can be adjusted in the Unity Inspector. Some values are serialized per scene object.

## Project layout

```text
Assets/
  Scenes/          Main menu, manual, and driving scenes
  Script/          Traffic rules, scoring, pickups, UI, and vehicle systems
  scripts/         Supporting vehicle, menu, and game manager scripts
  ...              Models, signs, pedestrians, materials, audio, and UI assets
Packages/          Unity package manifest and package lock
ProjectSettings/   Unity editor and project settings
Traffic Learning Game.pdf  Project poster
```

Key gameplay scripts include `ScoreManager`, `TimeManager`, `RedLightChecker`, `SpeedLimitZone`, `PedestrianHitPenalty`, `CarCollisionPenalty`, `DrivePickup`, `TimeItem`, and `Carcontroller1`. The scene files contain object placement and per-scene Inspector settings.

## Open the project

1. Install Unity Hub and Unity Editor **6000.0.59f2** (Unity 6).
2. In Unity Hub, choose **Add** and select this repository folder.
3. Open `Assets/Scenes/_Maimenu.unity` to start from the main menu. The project also includes `manual_gamestart.unity` and `game2.unity` scenes.
4. Let Unity import the project assets, then press **Play**.

The Unity build output and generated cache folders are not included. Unity recreates its `Library` cache when the project is opened. To create a local build, open **File → Build Profiles**, select the target platform, include the required scenes, and choose **Build**.

## Credits

Course project by Buabussakorn Chareontham, Piamsiri Kasemsomjai, Natdanai Changkan, and Puthimeth Boonpom (R19). The poster credits Visual Studio, Unity 6, and Procreate. Third-party art and audio assets remain subject to their original creators' licenses.

## Project information

- Engine: Unity 6 (6000.0.59f2)
- Genre: Educational driving simulator
- Setting inspiration: Pracha Uthit Road, KMUTT, Thailand
- Repository contents: Unity project source, scene data, project settings, assets, and project poster
- License: Not specified. Please contact the project team before reusing the project or its assets.

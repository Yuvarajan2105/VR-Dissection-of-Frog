# VR Frog Dissection

An interactive VR simulation for exploring frog anatomy, built in Unity with the XR Interaction Toolkit. Developed as an internship project.

## Overview

This project lets users perform a virtual frog dissection using natural VR interactions. Using a scalpel grabbed via ray interaction, users can make incisions that progressively reveal the frog's internal anatomy — starting with the skin, then the muscle layer beneath it.

## Features

- **Ray-based scalpel interaction** — grab the scalpel using the VR controller's ray interactor
- **Incision-triggered animations** — cutting at designated incision points triggers skin and muscle layer reveal animations
- **Guided progression** — muscle incision points stay hidden until the skin incision is completed, guiding the user through the correct dissection order
- **Visual incision guides** — glowing guide indicators highlight where incisions should be made

## Built With

- **Engine:** Unity 2022.3 LTS
- **VR Framework:** XR Interaction Toolkit (XRI)
- **XR Backend:** OpenXR
- **Target Platform:** Android (Meta Quest 2 / 3 / Pro / 3S)
- **Scripting Backend:** IL2CPP

## Requirements

- Meta Quest headset (Quest 2 or newer recommended)
- Developer Mode enabled on the headset for sideloading

## Installation

1. Download the latest APK from the [Releases](../../releases) page.
2. Enable Developer Mode on your Meta Quest (via the Meta Quest mobile app).
3. Sideload the APK using [SideQuest](https://sidequestvr.com/) or via ADB:
   ```
   adb install VRFrogDissection.apk
   ```
4. Launch "VR Frog Dissection" from the Unknown Sources / App Library section on your headset.

## Project Structure

```
Assets/
├── Scenes/           # Main scene (MainLab.unity)
├── Scripts/          # Core interaction and dissection logic
├── Materials/         # Materials and shaders
├── Models/            # 3D models (frog, scalpel, environment)
├── Texture/           # Texture assets
└── Samples/           # XR Interaction Toolkit sample assets
```

### Key Scripts

| Script | Purpose |
|---|---|
| `IncisionTrigger.cs` | Detects scalpel contact at incision points |
| `FrogAnimationController.cs` | Drives the frog's Animator to open skin/muscle layers |
| `FlapController.cs` | Controls the visual "flap" opening effect on incision |
| `IncisionGuideController.cs` | Manages the glowing visual guide indicators |
| `MuscleIncisionGate.cs` | Keeps muscle incision points hidden until the skin incision is complete |

## Development Notes

- Built and tested in the Unity Editor using the XR Device Simulator.
- Uses Git LFS for large binary assets (models, textures).

## Screenshots

<!-- Add screenshots below by replacing the paths with your actual image files -->

| Frog on the dissection table | Scalpel grab & incision | Muscle layer revealed |
|---|---|---|
| ![Frog setup](Screenshots/frog_setup.png) | ![Incision](Screenshots/incision.png) | ![Muscle layer](Screenshots/muscle_layer.png) |

## License

For academic/internship use only.

## Author

Yuvarajan

# UFeel Game Hub

[![Discord](https://img.shields.io/discord/1461581735631523900.svg)](https://discord.gg/TxYTDXMJkM)
[![License](https://img.shields.io/badge/License-Apache%202.0-blue.svg)](LICENSE)
![Unity](https://img.shields.io/badge/Unity-%23000000.svg?logo=unity&logoColor=white)
![Linux](https://img.shields.io/badge/Linux-FCC624?logo=linux&logoColor=black)
![Windows](https://img.shields.io/badge/Windows-0078D6?logo=windows&logoColor=white)

![C++](https://img.shields.io/badge/c++-%2300599C.svg?style=for-the-badge&logo=c%2B%2B&logoColor=white)
![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=csharp&logoColor=white)
![Espressif](https://img.shields.io/badge/espressif-E7352C.svg?style=for-the-badge&logo=espressif&logoColor=white)

Nine games you play with your face, eyes, hands, arms, voice and heartbeat, made with Unity and [UFeel](https://github.com/UFeel-dev/ufeel). The [Godot hub](https://github.com/UFeel-dev/ufeel-godot-game-hub) has the same games, and [ufeel.guitt.re](https://ufeel.guitt.re) presents the project.

![Game Hub](Documentation/Assets/game_hub.png)

| Game | How you play |
| --- | --- |
| [Maze](Documentation/Emotions/Maze/README.md) | Show the emotion a door asks for to open it |
| [Animals](Documentation/Emotions/Animals/README.md) | Remember which emotion goes with each animal |
| [Car](Documentation/EyeTracking/Car/README.md) | Drive with your eyes |
| [Fireflies](Documentation/HandTracking/Fireflies/README.md) | Pinch fireflies and carry them to their lantern |
| [Semaphore](Documentation/BodyTracking/Semaphore/README.md) | Hold your arms like signal flags to guide ships |
| [Escape Room](Documentation/SpeechToText/EscapeRoom/README.md) | Say what to do to get out |
| [Rhythm Game](Documentation/HeartRate/RhythmGame/README.md) | Hit the notes, your heart rate sets the difficulty |
| [Survivor](Documentation/Mixed/Survivor/README.md) | Move with your eyes and cast spells by voice |
| [Hush](Documentation/Mixed/Horror/README.md) | Stay calm, the monster hears your heartbeat |

## Play

Download the latest [release](https://github.com/UFeel-dev/ufeel-unity-game-hub/releases) for Linux or Windows, extract it, then run `GameHub.x86_64` or `GameHub.exe`. You need an x86_64 computer and a webcam, and a microphone for the speech games. A Bluetooth heart-rate strap or watch, or the [UFeel watch app](https://github.com/UFeel-dev/ufeel-watch), gives the heart rate.

The [controls](Documentation/GameHub/README.md) page lists the keys, the gamepad buttons and how to play without a keyboard. If something does not work, see [troubleshooting](Documentation/GameHub/Troubleshooting.md).

## Run it from the sources

You need Linux or Windows (x86_64), a webcam, Unity 6000.0.58f2 and Git LFS.

1. Run `git clone --recurse-submodules https://github.com/UFeel-dev/ufeel-unity-game-hub.git`. In a clone without the submodule, run `git submodule update --init`.
2. Open the folder with Unity Hub.
3. Open `Assets/Hub/Scenes/GameHub.unity` and press Play.

## Documentation

| Document | Description |
| --- | --- |
| [Controls](Documentation/GameHub/README.md) | Keyboard, gamepad, eye and hand control |
| [Troubleshooting](Documentation/GameHub/Troubleshooting.md) | Fixes for common problems |
| [Architecture](ARCHITECTURE.md) | System architecture and component overview |
| [API reference](Packages/com.ufcorp.ufeel/Runtime/API.md) | UFeel Unity API |
| [Contributing](CONTRIBUTING.md) | Contribution guidelines and checks |
| [Versioning](VERSIONING.md) | Version numbers and publishing a release |
| [Changelog](CHANGELOG.md) | Release history |
| [Security](SECURITY.md) | Vulnerability reporting |
| [Privacy](PRIVACY.md) | Camera, microphone and heart-rate data |
| [Disclaimer](DISCLAIMER.md) | Limitations and prohibited use |
| [Credits](CREDITS.md) | Music, models, fonts and their licenses |

## Privacy and limits

Nothing leaves the computer, see [Privacy](PRIVACY.md) for what is stored on it. The readings are estimates, not medical data (see the [disclaimer](DISCLAIMER.md)).

## License

The code is under the [Apache 2.0 license](LICENSE). The music, models and fonts keep their own licenses, see [Credits](CREDITS.md). The emotion model of UFeel is for non-commercial use only.

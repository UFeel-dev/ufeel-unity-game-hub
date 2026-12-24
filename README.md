# UFeel Game Hub

[![Discord](https://img.shields.io/discord/1461581735631523900.svg)](https://discord.gg/TxYTDXMJkM)
[![License](https://img.shields.io/badge/License-Apache%202.0-blue.svg)](LICENSE)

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


## Run it

You need Linux or Windows (x86_64), a webcam, Unity 6000.0.58f2 and Git LFS. The speech games need a microphone. A Bluetooth heart-rate strap or watch, or the [UFeel watch app](https://github.com/UFeel-dev/ufeel-watch), gives the heart rate.

1. Run `git clone --recurse-submodules https://github.com/UFeel-dev/ufeel-unity-game-hub.git`. In a clone without the submodule, run `git submodule update --init`.
2. Open the folder with Unity Hub.
3. Open `Assets/Hub/Scenes/GameHub.unity` and press Play.

The [controls](Documentation/GameHub/README.md) page lists the keys, the gamepad buttons and how to play without a keyboard. If something does not work, see [testing and troubleshooting](Documentation/GameHub/TestingTips.md).

## Work on it

- [Contributing](CONTRIBUTING.md) explains the checks to run.
- [Architecture](ARCHITECTURE.md) explains how the hub is built.
- [UFeel API](Packages/com.ufcorp.ufeel/Runtime/API.md) documents the package the games use.
- [Versioning](VERSIONING.md) explains how a release is published.
- [Changelog](CHANGELOG.md) lists what changed.

## Before you use it

Nothing leaves the computer, and [Privacy](PRIVACY.md) lists what is stored on it. The readings are estimates, not medical data, as the [disclaimer](DISCLAIMER.md) explains.

The code is under the [Apache 2.0 license](LICENSE). The emotion model of UFeel is for non-commercial use only.

# Changelog

> [<- Back to README](README.md)

## [Unreleased]

### Added

- **Hub**: a console in front of the player lists the rooms and has a keypad. Aim at it and press **E**.
- **Hub**: **Enter now** on the console, or **Q**, goes straight into the chosen room without the walk.

### Changed

- **Hub**: the room menu on the left shows only when it is in use.
- **Animals**: the tiger is smaller and looks closer to a real one.

### Fixed

- **Rhythm Game**: heart rates below 60 or above 180 BPM are now shown and recorded at their measured values.
- **Car**: the floating sphere is higher and no longer blocks the way to the car.
- **Fireflies**: the number on each lantern is readable, the bar no longer crosses it.

### Internal

- `GAMEHUB_AUTOMATED=1` also skips the privacy screen, without giving consent.

## [2.4.0] - 2026-12-28

### Breaking

- **Calibration**: players calibrate their eyes and emotions once more, older calibrations no longer load.

### Added

- **Hush**: a horror demo that follows the heart rate, stress and face. It replaces the Horror Room and its Heart Rate - Horror door. The house reacts to a startle, a laugh or an unhappy face.
- **Fireflies**: a hand-tracking game. Pinch fireflies, carry them to the lantern of their color and wave moths away.
- **Semaphore**: a body-tracking game. Hold both arms like the flags to spell each word and guide ships away from the rocks.
- **Hand control** (**X**): move in every menu with a hand. Point with the palm, pinch to select, close the fist to go back. A corner view shows the hand and where to move it.
- **Hands-free hub**: a room picked with the eyes or a hand is entered without the keyboard, up the stairs and through the door. In a room, a held fist or eyes closed for 1.5 s pause the game.
- **Players**: **Settings > Sensors > Players** recognizes the players who ask to be remembered and gives each one a name and their own calibrations. Off by default. See [Privacy](PRIVACY.md).
- **Survivor**: Mend, a spell that restores health.
- **Survivor**: the debug menu sets the level and turns level gains off.
- **Escape Room**: a trail of the six objects shows progress, and the end screen shows the time spent on each.
- **Heart rate**: the startup check shows when the watch app sends the wrong code.
- **Credits**: the assets and software used are listed in [Credits](CREDITS.md).
- **Settings**: key bindings are grouped in tabs by game.
- **Settings**: **Performance mode** in **Display** makes the game smoother on a slow computer when set to Light. Tracking then updates less often.

### Changed

- **Interface**: Survivor, Maze, Car, Rhythm Game, Escape Room and Animals each have a redesigned interface with less text. Screens now look the same as in the Godot hub.
- **Hub**: the room menu shows each door as a plate with its color and number.
- **Hub**: new doors, with new sounds.
- **Eye control** (**N**): works in every list menu and stays on at the next launch. Blinking twice selects, closing the eyes for 1.5 s goes back.
- **Rooms**: you walk through the door both ways, without reloading the hub, for rooms that support it.
- **Survivor**: each stage has its own floor, generated again for every run and without edges. Enemies left far behind come back around the player.
- **Survivor, Maze and Hush**: the entry that leaves the game is named Lobby.
- **Survivor**: with French speech, only the spells, the level-up cards and the words to say are in French.
- **Maze**: the level menu is a map with the best time of each level.
- **Car**: the path on the ground shows driving, braking and reversing by color, and replaces the gear pad. The car tilts less.
- **Car**: a new car model, bushes, ground and direction arrow. The finish is a giant door that opens on the lobby.
- **Escape Room**: new furniture, wooden walls, a new floor, and a window that sways in the wind until you close it.
- **Escape Room**: the clues are written by hand on a note, in chalk and in ink, and typed on the screen.
- **Animals**: new animals, which move while they wait, and a new stage.
- **Car**: blinking twice stops the car or starts it again. Closing the eyes no longer stops it.
- **Rhythm Game**: two new songs, High-Energy Adventure Theme and Flying Temple, replace Wolves.
- **Rhythm Game**: a heart monitor look, with the Standard skin in the options. Song select draws the difficulty against the heart rate, and results draw the run.
- **Camera**: the picture is mirrored.
- **F1 panel**: a two-column table, with the tracked hands and body drawn on the camera picture.
- **Eye tracking**: calibrations succeed more often, and the calibrated gaze is steadier and more accurate, also near the edges of the screen.
- **Emotions**: a new emotion model, for non-commercial use only.

### Fixed

- **Survivor**: a spell lights up again when its cooldown ends.
- **Hub**: **Back to lobby** no longer keeps every door closed.
- **Hub**: no error when the lobby unloads while a room door is open.
- **Escape Room**: objects no longer go dark under the flashlight.
- **Maze**: the camera no longer sees through the walls.
- **Animals**: the player starts centered in front of the stage.
- **Survivor**: the third chill of a Blizzard freezes the enemy.
- **Survivor**: leaving a run while the voice recognition loads no longer ends the next run.
- **Survivor**: a voice recognition failure during a pause or an upgrade choice is reported.
- **Survivor**: shuffling a chest keeps its spell levels.
- **Maze**: in a hint room, a door asking for the same emotion no longer delays the hint.
- **Animals**: no animal appears after the time is up.
- **Rhythm Game**: after a retry, the average timing no longer counts the previous attempt.
- **Microphone**: speech works when a microphone is plugged in after the start, or again after it was lost or the sound system restarted.
- **Heart rate**: it comes back after Bluetooth restarts.
- **Pause**: the game stops while the startup check, privacy, microphone, camera or players screen is open.
- **Car**: it no longer drives on under an open screen, its engine is silent during a pause, and the finish line counts once.
- **Escape Room**: the voice and the keys to listen again or get a hint do nothing while a menu is open.
- **Hub**: the pause menu no longer offers the lobby while a door is open, and the welcome screen hides under another screen.
- **Hub**: moving the mouse while the game starts no longer turns the player.

### Internal

- `SolidMeshBuilder` builds the 3D models shared by both hubs, such as the car and the monster of Hush.
- Shared screens draw meshes through `IUiLayer.Drawing`. `UiMeshBatch` keeps a drawing as a GPU mesh.
- `IUFeel.HeartRateStress` exposes `UFeelAPI.HeartRate.Stress`.
- The renderer uses Forward+.
- CI runs the C# analyzers on `Assets/Shared` and reports the coverage of the shared tests, as a warning only.
- Shared members that neither hub used are removed.
- `GAMEHUB_AUTOMATED=1` runs the hub for a script. See [Contributing](CONTRIBUTING.md).
- The assets of the Unity Asset Store are removed.
- The rules of every game, the hub door menu, the welcome screen, the key bindings, the menu lists and the painted icons moved from engine scripts to the shared code, with tests.
- Play mode tests load every scene and walk through the doors. CI runs them on demand.
- `RoomExitTrigger` and the `RoomReturn` anchor are removed.

## [2.3.0] - 2026-12-08

### Breaking

- **Eye tracking**: players calibrate again. Calibrations from UFeel 2.0 no longer load.
- **Watch**: the app needs the pairing code shown in the F1 panel and the startup check.
- **Package**: UFeel is now the [ufeel-unity](https://github.com/UFeel-dev/ufeel-unity) submodule. Clone with `--recurse-submodules`.

### Added

- **Survivor**: the game from the Godot hub replaces the prototype. Steer with the eyes and cast spells by voice, through four stages with bosses, spell evolutions, elites and permanent upgrades. See its [README](Documentation/Mixed/Survivor/README.md).
- **Windows**: x86_64 builds.
- **Gamepad**: movement, look, game actions and menus. On-screen hints follow the device used last.
- **Privacy**: a consent screen at the first launch, before any camera or microphone opens. See [Privacy](PRIVACY.md).
- **Startup check** (**F5**): tests the camera, face, lighting, microphone and heart rate, with a fix for each.
- **Speech language**: French or English, in **Settings > Audio**.
- **Camera choice**: in **Settings > Sensors** and the startup check, with an optional higher resolution.
- **Heart rate**: Bluetooth straps and watches, with heart-rate variability and `UFeelAPI.HeartRate.Stress`.
- **Hub**: jump with **Space**. Eye control (**N**) changes room with a side glance and opens it when the eyes stay closed, without calibration.
- **Car**: **R** puts an overturned car back on its wheels.
- **Demo mode**: `--ufeel-video PATH` or `UFEEL_VIDEO=PATH` plays a video instead of the camera.
- **F1 panel**: processing times, and why the camera is unavailable.

### Changed

- **Car**: it only turns when the player looks far left or far right.
- **Pause**: losing the window focus opens the pause menu.
- **Camera**: an unplugged or busy camera reopens without restarting the game.
- **Speech**: a voice command ends sooner after its last word.

### Fixed

- **Escape Room**: a command acts only when its whole phrase is said in one breath.
- **Car**: it no longer falls through the terrain or drives off the map, and it starts on the ground under the arrow.
- **Hub**: a game that finishes loading after another door was picked no longer replaces the hub.
- **Hub**: the Car and Escape Room no longer act inside the hub while their door is open.
- **Hub**: pressing Interact in a doorway enters the room instead of letting the player walk out of the hub.
- **F1 panel**: a long sentence no longer runs over the heart rate.
- **Text**: "œ" and the arrows in key hints show.

### Internal

- Both hubs share their engine-free code in `Assets/Shared`, with unit tests in CI.
- The hub requires UFeel 2.3.0 and refuses to start UFeel with another version.
- CI is split into Lint, Test and Build. Pushing to `release` runs only the release workflow.
- UFeel logs to the game log, needs no `libdbus`, and ships its licenses with the game.

## [2.0.0] - 2026-11-30

### Added

- **Maze**: a generated labyrinth with seven levels, an Unlimited mode, special rooms, a minimap and saved progress. Fog doors replace the teleports.
- **Rhythm Game**: rebuilt in the style of osu!mania, with song select, hold notes, options and a results screen. The heart rate sets the difficulty instead of the tempo. **Tools > Rhythm Game > Add Song** adds songs.
- **Hub**: a round room with a staircase up to the selected door, a welcome screen, and rooms visible through their doorway.
- **Settings**: volumes, mouse, field of view, flashlight, fullscreen, VSync and key bindings, saved between sessions.
- **Calibration**: emotion (**F2**) and eye tracking (**F3**).
- **Sound**: music and footsteps in the rooms, and new sounds in the hub and games.
- **Flashlight**: **T** toggles it, and it follows where the player looks.
- **Camera panel**: it outlines the detected face and shows the probability of the emotion.

### Changed

- **Car**: driven entirely with the eyes, with the keyboard as a fallback. **G** switches to the direction mode. It has a real body and cabin, and can no longer be left.
- **Hub**: doors are picked in a room menu with the mouse, arrow keys, door number or eyes.
- **Escape Room**: only its commands are recognized, as full sentences with an action and an object.
- **Pause**: the menu opens with **Esc** instead of **M**, and calibrations pause the game.
- **Rhythm Game**: **Page Down / Page Up** change the scroll speed, and **- / =** the audio offset.

### Removed

- **Emotions**: contempt, which the model never reports.
- **API**: `EyeTracking.CalibrationKey`, `EyeTracking.Calibrate()`, and the microphone selector members of `SpeechToText`.
- **Interface**: the UFeel IMGUI overlays.

### Fixed

- **Hub**: touching a closed door no longer drops the player into the void.
- **Hub**: picking a door twice, or another one too early, no longer leaves a door in the wrong place.
- **Linux**: key names follow the keyboard layout.
- **Editor**: the camera is released after a script reload, and Play mode stops before recompiling.

### Internal

- UFeel 2.0 ships only the French speech model, which makes the game much smaller. The emotion model runs on ONNX, without libtorch.
- `UFeelAPI` adds `CameraFeed`, `SpeechToText.SetVocabulary`, `ClearVocabulary` and `SetClearDelay`, `EyeTracking.IsInUse` and `CancelCalibration()`.
- An exception in a `SnapshotPublished` handler no longer stops the UFeel thread.
- The UI kit is in `GameHub.Common`, and Maze levels are assets.
- Pull requests build the game. Releases use the version in `VERSION` ([Versioning](VERSIONING.md)).

## [1.1.0] - 2026-11-22

### Changed

- **Hub**: the Testing Room is now the Game Hub.

### Fixed

- **Hub**: the Horror door, the pause menu Quit button and the door selection buttons work again.
- **Escape Room**: the camera works again.
- **Horror Room**: the red filter works again.
- **Rhythm Game and Horror Room**: they keep running without a heart rate reading.
- **Editor**: the pause state no longer persists across play sessions.

### Internal

- The project is organized by feature, with one `GameHub.*` assembly and namespace each.
- Empty and demo scenes, unused assets and packages, the mirror workflow and `tools/refresh-package` are removed.

## [1.0.0] - 2026-11-22

### Added

- **Eye tracking**: a calibration screen. Its profile loads by itself.
- **API**: `EyeTracking.Gaze`, `BlinkCount` and `HeadWeight`.
- **Linux**: builds ship the UFeel dependencies and models.

### Changed

- **UFeel**: it runs natively on a background thread, and a feature runs only while it is read.
- **API**: `UFeelAPI.Gaze` and `GazeDirection` are renamed to `EyeTracking` and `EyeTrackingDirection`.
- **Eye tracking**: `EyeTracking.Directions` and `IsBlinking` work without calibration. `IsBlinking` means both eyes closed.

### Fixed

- **Speech**: rules no longer match in the wrong direction or fire on empty speech.
- **Calibration**: profiles load from any path.

### Internal

- `tools/update-ufeel.sh` syncs the UFeel package.

[Unreleased]: https://github.com/UFeel-dev/ufeel-unity-game-hub/compare/v2.4.0...HEAD
[2.4.0]: https://github.com/UFeel-dev/ufeel-unity-game-hub/compare/v2.3.0...v2.4.0
[2.3.0]: https://github.com/UFeel-dev/ufeel-unity-game-hub/compare/v2.0.0...v2.3.0
[2.0.0]: https://github.com/UFeel-dev/ufeel-unity-game-hub/compare/v1.1.0...v2.0.0
[1.1.0]: https://github.com/UFeel-dev/ufeel-unity-game-hub/compare/v1.0.0...v1.1.0
[1.0.0]: https://github.com/UFeel-dev/ufeel-unity-game-hub/releases/tag/v1.0.0

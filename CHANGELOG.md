# Changelog

> [<- Back to README](README.md)

## [2026-12]

### Added

- Survivor: Mend, a defense spell that restores 1 health. Health changes show as `+1` and `-1` on the player.
- Hush (Mixed), a horror demo whose lights, music, heartbeat, scares and monster follow the heart rate, stress and face. It has a breathing prologue, fuses, a monster that hears the heartbeat, wardrobe meditation, an escape and a heart timeline at the end. In debug builds or with `--horror-debug`, **F9** shows the signals and **F8** opens the debug options, with rebindable debug keys that are off by default. Its game is engine-free in `Shared/Horror` and also runs in the Godot hub. It replaces the Horror Room proof of concept and its Heart Rate - Horror door. `IUFeel.HeartRateStress` exposes `UFeelAPI.HeartRate.Stress`.
- **Settings > Controls > Key bindings** groups the keys in tabs by game.
- The hub requires ufeel 2.3.0 (`UFeelVersion.Required`). UFeel does not start when the package is pinned to another version or holds another native library, and the startup check shows why.
- Windows x86_64 builds. Pull requests and releases build the game for Linux and Windows, and releases publish `GameHub-v<VERSION>-windows-x86_64.zip` next to the Linux archive.
- Gamepad support, wired Switch pads included: movement, look, game actions, menus and settings. **+** pauses. On-screen hints follow the device used last. See the controls page.
- A privacy screen at the first launch. UFeel opens no camera or microphone before the player accepts. **Settings > Sensors > Privacy** shows it again. [Privacy](PRIVACY.md) page.
- A startup check after it, and on **F5**, for the camera, face, lighting, microphone and heart rate, each with its fix, then both calibrations. It opens by itself at the first launch only, unless **Hide at startup** is unticked in it.
- Demo mode: `--ufeel-video PATH` or `UFEEL_VIDEO=PATH` plays a video instead of the camera, from an MJPEG .avi file or an image sequence (see the UFeel API page to convert a video).
- The watch is paired with the code shown in the F1 panel and the startup check. Packets without it are ignored, so the watch app needs the code. **Settings > Sensors > Watch code** draws a new one.
- The F1 panel shows the processing time of emotions and eye tracking, and why the camera is unavailable.
- UFeel messages go to the game log instead of stderr.
- The UFeel license, its third-party notices and licenses ship with the game.
- UFeel reads paired Bluetooth heart-rate straps and watches. Their heart-rate variability is shown in the F1 panel, and gives `UFeelAPI.HeartRate.Stress`.
- **Settings > Sensors > Camera** and the startup check pick the camera, and can ask it for 1280x720 in MJPG for sharper eyes. The menu shows the size the camera delivers. The choice is saved. An infrared default camera is skipped. Each camera and microphone is listed once, with the default one marked.
- Room menu eye control (**N**) shows the selected room on a large card, with the previous and next rooms on the sides of the screen. A quick glance to a side and back changes room, and keeping the eyes closed for 1 s opens it. Slow eye-tracking drift and blinks do nothing. A ring like in the Car shows the glance and fills while the eyes are closed. It needs no calibration.
- Jump in the hub with **Space**, like in the Godot hub.
- **Settings > Audio > Speech language** switches speech recognition between French (default) and English without restarting. The Escape Room commands, hints, clues and end card follow it. The game ships the English speech model next to the French one.
- Survivor, from the Godot hub, replaces the eye-tracking prototype, behind the "Mixed - Survivor" door. Spells are cast by voice, with four stages and their bosses, evolutions, elites, wave events, permanent upgrades, a Bestiary, a results screen, a debug menu on **F9** and layered music. [Survivor README](Documentation/Mixed/Survivor/README.md).
- Survivor: a Spellbook in the start menu, by role, with the phrase, effects, damage, cooldown, range, casts and kills of each spell and evolution. A spell cast once shows a live preview on dummies, staged for that spell.
- Survivor: the debug Player tab shows the gaze grid, with the direction the eyes pick.
- Table, button and chip grid UI components in `Shared/Common/UI/Layer`, drawn through `IUiLayer` (`UnityUiLayer`), and a lock icon.

### Changed

- The Survivor has its own interface style. The main menu is a panel list like the other menus, level-up choices are medallions, and panels, the spellbook, results and the HUD share one sigil style with a glyph for each spell and upgrade. Results list each spell by full name with its damage, kills and casts. HUD spell chips sit on one grid, with evolutions two cells wide.
- Survivor: each stage has its own floor, generated again for every run. The Grove has trails, stumps and sunlit clearings. The Crypt has catacomb galleries with grave slabs, candles and flooded stone. The Ember Wastes have basalt columns over glowing lava tubes. The Rift has tears into the void and cracks showing the other stages. The start area matches each stage.
- `UiMeshBatch` records a drawing once and `IUiCanvas.Mesh` draws it again. Both hubs keep it as a GPU mesh, so the Survivor floor costs almost nothing per frame.
- Hush has its own warm interface. Fuses show as icons, prompts as a keycap with a verb, the wardrobe breathing guide as a thin ring, and the end screen draws the heart rate as a line colored by fear with the scares marked on it.
- Escape Room: a trail of the six objects at the top shows progress. The hint hangs on the current object with each word underlined once heard, and the end screen shows the total time and the time spent on each object. Its interface is engine-free in `Shared/EscapeRoom`.
- Escape Room: the room is scaled to the player and you enter it through its own door, sized like the hub door, which shuts behind you. At the end the door opens on its hinge onto the hub, and walking through puts you on the landing at the top of the stairs without reloading the hub (`GameFlow.OpenWayBack`). The flashlight lights the other side of a portal. The sofa has collisions, the radio clue sits centered above the radio, and objects no longer go dark under the flashlight (the renderer uses Forward+, with no per-object light list). The book stays on its table (its prefabs are no longer static), and the door shut and the hint position find the player camera without the `MainCamera` tag.
- Rooms: the hub door and the room door are one two-sided link that you walk through both ways. The hub stays shown until you are 1.2 m inside the room, and the room is unloaded once you are 1.2 m back in the hub. The portal screen is a short box behind the doorway, so it is not clipped when the camera passes through it. `RoomExitTrigger` and the `RoomReturn` anchor are gone.
- Survivor shows its screens again. A label with no text set no longer throws in the HUD.
- Hub: the doors hang flush against the wall (carousel radius 20.29), and the entry opening, portal and plug wall match the 1 x 2.1 door leaf.
- The hub room menu shows each door as a plate in its door color with its number, and marks the selected row with an ajar door. Eye control shows the same plate on its card.
- Animals shows its level, matches and time inline, and its cards say which emotion to show. Maze, Car and Escape Room cards and hints are shorter, the Car control instructions fade after 10 s, and the Escape Room end card shows the escape time.
- CI is split into the Lint, Test and Build workflows, run on pull requests to `main`. Lint checks the C# formatting, the workflows, the UFeel version and the `.meta` files. Pushing to `release` runs only the release workflow, which reuses Build to create the release archives.
- The UFeel package moved to its own repository, [ufeel-unity](https://github.com/UFeel-dev/ufeel-unity), used as a Git submodule in `Packages/com.ufcorp.ufeel`. Clone with `--recurse-submodules`. `tools/update-ufeel.sh` moved there as `Tools~/update-ufeel.sh`.
- UFeel speech now uses the official Vosk 0.3.45 library. A voice command ends 0.4 to 0.6 s after its last word, and the debug End silence goes down to 0.2 s, its new floor.
- Both game hubs share their engine-free code (`Shared/`, from the Unity hub), with unit tests run in CI: the Rhythm Game logic and records, the Escape Room speech matching, the pause menu, settings, key bindings, UFeel screens, scene flow, door categories, the sound synths and the whole Survivor game. The engine parts are injected (`HubServices`, `IHubUi`, `IUFeelViews`, `IUiLayer`).
- Escape Room: words spoken more than 4 s apart no longer combine into a command.
- The hub welcome screen waits until the privacy screen, the startup check and the calibrations started from it are closed.
- The pause menu opens when the game window loses focus.
- UFeel 2.2: an unplugged or busy camera is reopened without restarting the game. Eye-tracking calibrations from UFeel 2.0 no longer load, so players calibrate again.
- UFeel carries its own D-Bus client, so Bluetooth heart rate needs no `libdbus` on the player's system, only BlueZ.
- Shared screens can draw meshes through `IUiLayer.Drawing`. `UiMeshCanvas` and `UiTriangulation` moved from Survivor to `Shared/Common/UI/Layer`.
- Car: the path is drawn on the ground without text. It is green with chevrons ahead when driving, yellow and shortening to a stop line when braking, red with chevrons pointing back in reverse, and it bends with the steering. The gear pad is gone, and in the look up and down mode the path blends toward the next gear while the gaze holds. The camera sits higher, the car tilts much less, and an overturned car no longer sinks through the ground. Its HUD is engine-free in `Shared/Car`.
- Maze: the level menu is a fogged map of one route through the 7 levels and the unlimited mode, with corridors in each level's emotion colors, a marker that walks room by room, the best time per level, and **R** twice to reset. After a level it shows the time and walks to the next level, which starts by itself (**Enter** skips). Each closed door fills like a liquid with its own emotion, and the nearest full door opens. Its screens are engine-free in `Shared/Maze`.
- The F1 panel is a two-column table: emotion, eye tracking, heart rate (or the pairing code while not connected), heart-rate variability, speech and processing times.
- Rhythm Game: a heart monitor look, with a Standard skin in the options. Notes are hearts by default, and arrows and circles remain. Song select draws the difficulty as a curve against the heart rate with Base and Scaling sliders, and shows the note density, the best run and the live heart rate. Results draw the run as a monitor strip with the heart rate, level and misses, and a failed run flatlines. Pause sits beside the playfield, and the HUD layout is edited on the real playfield. Options have four tabs with live previews, the key screen shows a heart above each lane, and the offset calibration shows each tap on an early-late line. Its screens are engine-free in `Shared/RhythmGame/Presentation`.
- Every screen drawn through `IUiLayer` looks like in the Godot hub. Transparent parts blend as in gamma space, and mesh drawings keep their exact colors near black.

### Fixed

- Car: the driving path shows when the Car is opened from the hub, not only when its scene runs alone.
- The French upgrade texts with "œ" and the key hint arrows show every character, and measuring them no longer logs a static font asset warning.
- The F1 panel gives the speech its own row and shows its latest words, so a long sentence no longer runs over the heart rate.
- Car: the car no longer falls through the terrain or drives off the edge of the map. A car that still ends up under the terrain is put back on the surface.
- Hub: a game that finishes loading after another door was picked no longer replaces the hub.
- Hub: the Car and Escape Room no longer act inside the hub while their door is open. They load away from the hub, and the Escape Room starts its radio, hints and speech detection once the player walks in.
- Hub: pressing Interact while standing in a doorway enters the room instead of letting the player walk out of the hub.
- Hub: closing a calibration started from the startup check, or finishing it, returns to the check.
- Hub: the camera picker opened from the startup check hides the check until it closes.
- The mouse stays free under the startup check. Starting a scene no longer locks it, which lost it when the window lost focus.
- Car: the car starts on the ground under the arrow, also when the game is entered from the hub.
- Escape Room: a command acts only when its whole phrase is said in one breath. A single word, talk around the command or speech the room does not know no longer opens the next step. UFeel 2.3 gives each spoken word with its confidence.
- Maze: the camera no longer sees through the walls.
- Animals: the player starts centered in front of the stage.
- Hub: leaving a room with **Back to lobby** from the pause menu no longer keeps every door closed.
- Hub: no error when the lobby unloads while a room door is open.

## [2026-11]

### Changed

- Car eye driving: the car only turns when the player looks far left or far right, and goes straight around the middle of the screen.
- Escape Room commands need full sentences again (an action and an object, such as "allume la lumière" or "active la lampe"). One table defines each command's alternatives, and the recognition, the speech vocabulary and the hints come from it.
- UFeel 2.0: the Escape Room only recognizes its commands, which makes it more accurate. The package ships only the French speech model and a library without debug info (116 MB instead of 417 MB).
- UFeel library updated to the latest release, used through the shared `UFeel.Core` C# adapter (`Runtime/Core`).
- UFeel library update: camera frames are processed without copying them through C#, and an exception in a `SnapshotPublished` handler no longer stops the UFeel thread.
- Native processing runs on a background thread. Features run only while read.
- `UFeelAPI.Gaze`/`GazeDirection` renamed to `UFeelAPI.EyeTracking`/`EyeTrackingDirection`.
- `EyeTracking.Directions` and `IsBlinking` work without calibration. `IsBlinking` means both eyes closed, with hysteresis. Blinks no longer interrupt the position or directions.
- Project reorganized by feature: `Assets/Hub`, `Assets/Common`, `Assets/Games/<Category>/<Game>` and `Assets/ThirdParty`, with one `GameHub.*` assembly and namespace per feature.
- The Testing Room is now the Game Hub (`GameHub` scene, `Documentation/GameHub`).
- Game scripts use private serialized fields, shared input, scene flow and heart rate helpers, and no longer compile into the UFeel package assembly.
- Rhythm game rebuilt in the style of osu!mania. The heart rate sets the difficulty level instead of the tempo.
- The rhythm game's UI kit moved to `GameHub.Common` (`Common/Scripts/UI/Kit`). The hub, the pause menu, the Animals, Maze and Escape Room HUDs and the door labels use it, with the Barlow Semi Condensed font.
- Door selection is a room menu with one sub-menu per category, driven by the mouse, the arrow keys, a typed door number or the eyes. The hub shows its key shortcuts.
- While the mouse is free (Tab), the player stands still and the arrow keys drive the menus.
- Eye control of the room menu: looking left or right moves after a short dwell and repeats while held, closing the eyes for 0.7 s selects, with an indicator under the menu. It replaces the double blink.
- The car is now fully driven with the eyes. By default it heads where the player looks on screen, and **G** switches to the direction mode (looking up or down shifts between Drive, Stop and Reverse, left or right steers). The keyboard stays as a fallback. The car can no longer be left, and has a body, cabin, wheels and lights instead of a box.
- Settings are split into Audio, Display, Controls and Calibration tabs (Tab or click). The microphone selector moved from the pause menu to Audio, and key bindings to Controls. Submenus, calibrations and the calibration reset have their own icons. New settings: field of view and invert mouse Y.
- Car eye driving: the car cruises toward where the player looks, the bottom of the screen brakes then reverses, and closing the eyes stops it. Gaze steering is smoothed.
- Key hints and bindings show **Tab**, **Space** and **Enter** by name instead of their invisible characters.
- Rhythm Game hotkeys: **Page Down / Page Up** change the scroll speed and **- / =** the audio offset, clear of the F2 to F4 calibration and microphone keys.
- Rhythm Game options are split into Gameplay, Timing, Display and Heart rate tabs, with a **Reset to defaults** (press twice) that keeps the keys and HUD layout. Keys and HUD layout show a submenu arrow, Calibrate offset a play arrow.
- Door numbers in the room menu start at 1. The pause menu's Quit entry is now Exit.
- The pause menu offers Lobby only outside the hub.
- The Maze is now a generated labyrinth with seven levels, walkable fog doors instead of teleports, and new room visuals.
- The flashlight now follows where the player looks, in the hub and the Maze.
- The player's capsule is hidden from the camera but still casts a shadow.
- The emotion model now runs through ONNX, without libtorch.
- Calibration screens pause the game time while shown.
- The pause menu opens with Esc instead of M. Esc still goes back in menus first.
- Softer menu sounds, played by every menu, including eye-driven moves.
- All room music, hub and Maze included, crossfades on room changes. The Maze track is tenser.
- Footsteps in every walkable room, the Car and Escape Room included, and quieter. The Escape Room TV is a soft generated murmur, and the TV and radio voice are much quieter.

### Added

- Car: **R** puts an overturned car back on its wheels.
- Pull requests build the game with GameCI.
- `UFeelAPI.SpeechToText.SetVocabulary`, `ClearVocabulary` and `SetClearDelay`.
- The camera panel outlines the detected face and shows the dominant emotion's probability.
- `VERSION` holds the release version and sets the build version. The release workflow validates it, tags `v<VERSION>` and publishes pre-releases ([Versioning](VERSIONING.md)).
- **Settings > Controls > Key bindings**: rebind gameplay keys, with swap on conflict and reset to defaults. Key hints follow the bindings.
- Music in the Animals, Car, Survivor, Horror Room and Escape Room scenes, with a distinct track for Car (driving groove), Animals (marimba) and the Escape Room (music box melody and clock), and sound cues in Animals, Car, Survivor and the Escape Room.
- Animals plays the Maze charge sound while the expected emotion fills the bar.
- Emotion calibration (F2, or **Settings > Calibration > Emotion calibration**): the player acts each emotion for a few seconds in front of the camera and the emotion model adapts to their face. The profile is saved and loaded at startup, and **Settings > Calibration > Reset emotion calibration** returns to the general model. Emotion games hint at it once per session while the emotions are not calibrated.
- **Settings > Calibration > Eye-tracking calibration** starts the eye-tracking calibration (F3).
- Settings screen in the pause menu: master, music and effects volume, mouse sensitivity, flashlight intensity, fullscreen and VSync, saved between sessions. Every audio source goes through the `GameMixer` Music or Effects group.
- Eye-tracking calibration overlay (F3) and automatic loading of the shared calibration profile.
- Linux player builds ship `dependencies/` and `models/`.
- `tools/update-ufeel.sh` to sync a ufeel package.
- `EyeTracking.Gaze`, `BlinkCount` and `HeadWeight`.
- `EyeTracking.IsInUse`, `EyeTracking.CancelCalibration()` and `UFeelAPI.CameraFeed`.
- Rhythm game song select, Base and Scaling difficulty sliders, options and a results screen with a heart rate graph.
- Rhythm game charts generated from the song audio, with hold notes.
- Rhythm game options: arrow or circle notes, key labels, and song speed from 50% to 200% following the heart rate (100% by default).
- **Tools > Rhythm Game > Add Song** to add rhythm game songs.
- Maze level select with saved progress and an Unlimited mode.
- Maze levels defined as assets (`MazeLevelDefinition`, `MazeCatalog`).
- Maze special rooms (hint, bonus, trap), one-way and closing doors, room shapes and a minimap.
- Maze sound design: ambient drone, footsteps, door charge, open and close sounds, and special room cues.
- New round hub room with textures, dust, fog and a coloured light above each room door.
- The selected door stops halfway down and a staircase rises up to it.
- Hub sounds (ambient music, menu, carousel, footsteps) and a welcome screen on first launch.
- Rooms with a `Root` are shown through the doorway. Walking through teleports the player inside, and picking another door unloads the room.
- **T** toggles the flashlight.
- `MenuEntry` icon and disabled state, `UiCanvas.Create` option to stay visible under menus.

### Removed

- The contemptuous emotion (`EmotionType.Contemptuous`), which the model never reports. Maze levels keep their emotions.
- Empty Environment, Runner and UnlockWorld scenes, the API testing scene, third-party demo scenes and unused assets.
- Unused packages (HDRP, Visual Scripting, Timeline, AI Navigation, Collab, VS Code, Multiplayer Center, Test Framework).
- The inactive mirror workflow and the `tools/refresh-package` script.
- Rhythm game lane-changing notes, camera panning and the `Activator` and `PerturbatorDetector` tags.
- UFeel IMGUI overlays, `EyeTracking.CalibrationKey`, `EyeTracking.Calibrate()`, `SpeechToText.MicrophoneSelectorKey`, `IsMicrophoneSelectorVisible` and `Show/HideMicrophoneSelector`.

### Fixed

- Car eye driving: the car pushes with full force at the gaze cruise speed, so it no longer stays stuck where friction held the reduced force back.
- `tools/update-ufeel.sh` removes the folders and `.meta` files of deleted models.
- Linux builds named keys as on QWERTY whatever the layout. Key names now come from the X11 keymap.
- Touching a closed hub door no longer hides the hub and drops the player into the void.
- UFeel kept the camera open after a script reload in Play mode until Unity was closed. It now stops before the reload and starts again after.
- Changing a script in Play mode broke the running game. Play mode now stops before recompiling.
- Speech rules matched in the wrong direction and fired on empty speech.
- Calibration profile paths were passed as UTF-16.
- The Heart Rate - Horror door targeted a missing scene.
- Picking another door before the carousel stopped left a door lowered, and picking a door twice kept it raised.
- The pause menu Quit and hub door selection buttons targeted wrong assemblies.
- The Escape Room camera and Horror Room red filter references were lost.
- The rhythm game stalled and the Horror Room effects stopped without a heart rate reading.
- The pause state persisted across play sessions in the editor.

## [2026-07]

### Added

- Adding Levenshtein distance in Escape room scene to improve speech recognition tolerance.
- Adding progress bar in Animals's memory game.
- Adding back Eye Tracking Car scene
- Integrating our own emotion detection model


## [2026-06]

### Added

- Animals's memory game.

### Fixed

- Escape room can now be access through Hub (fix name issue).

## [2026-05]

### Added

- Debug HUD toggle (`UseDefaultDebugHUD`) and Escape Room-specific HUD customization.

### Fixed

- Speech manager now starts the API reliably, general cleanup.

## [2026-04]

### Added

- Static analysis baseline via `.editorconfig` and `Directory.Build.props`.
- Heartbeat rhythm game content for Testing Room (scenes/assets/models) and in-room guidance elements.

### Fixed

- Removed unused Heartbeat room assets and tuned gameplay values.

## [2026-03]

### Added

- Heart rate Horror Room POC (scene, effects scripts, audio assets).
- Escape Room scene.

## [2026-02]

### Added

- Reworked carousel system with a cleaned-up file/scene structure.
- Debug stack: `UFeelDebugHUD` and visual debug mode for API/receivers.
- Project documentation: API README, internal documentation links, and `ARCHITECTURE.md`.
- Expanded `DISCLAIMER.md` with additional prohibited use cases and non-responsibility clauses.

### Changed

- Refactored `UFeelAPI` to static usage.
- Updated trigger behavior and Python server integration.
- Improved door selection UI sizing.

### Fixed

- Naming consistency for UFeel and asmdef/asmref files.
- Unique file handling per data type.
- Removed outdated code and corrected graphics settings details.
- Fixed carousel door behavior and Testing Room door setup.

### Merged

- Merged `api-unity` into Testing Room.
- Merged Testing Room into `main`.

## [2026-01]

### Added

- Apache 2.0 license.
- `CONTRIBUTING.md`.
- `DISCLAIMER.md`.
- Documentation move/restructure for Testing Room.

## [2025-12]

### Added

- Speech-to-text detection integrated into API (Python + Unity receiver).
- Heart rate sensor (Python) and Unity API receiver.
- Frame text rendering for debugging.

## [2025-10 - 2025-11]

### Added

- Doors and Testing Room scenes for speech recognition and heartbeat.
- Base version without detection.

### Changed

- Upgraded Unity to stable LTS version and restored flashlight support.

### Fixed

- Emotion detection and eye tracking behavior in Unity scenes.

## [2025-07]

### Changed

- Model activation logic improvements and notes on multi-model frame handling.

## [2025-06]

### Added

- Base API and initial API documentation.
- TCP transport and `ClientBase` foundation.
- Enable/disable Python detectors from C#.
- Integrated emotion detection into Testing Room.
- Eye tracking template improvements (sphere movement, distance handling, vehicle control, finish line).
- Textured terrain for eye tracking scene.

### Changed

- Door behavior improvements (lowering/rotation) and scene-loading synchronization before door opening.
- Disable room after entering a new scene.

### Fixed

- Asynchronous Python process handling.

## [2025-05]

### Added

- Testing Room base lighting and scene improvements.
- Carousel system, door prefabs, automated door placement tooling, and door selection panel.
- Chain extension system, scene swapping, and door open-before-swap flow.
- Base corridor with additive scene loading, additive load on door trigger.

### Changed

- Directory restructuring and door setup workflow improvements.
- Larger door trigger and scene alignment adjustments.
- Front-wall split/open logic for transitions, door positioning against walls.

## [2025-03]

### Added

- Initial Unity project setup and configuration.
- Emotion detection and eye tracking scenes, servers, and Unity integration.
- Generic receiver/server-controller layer and singleton-based management.
- Demo game with emotion-driven door logic, scoring, and debug controls.

### Changed

- Dependency/requirements updates and demo scene refinements.

### Fixed

- Disabled/adjusted mirroring GitHub Actions and improved eye-tracker stability.

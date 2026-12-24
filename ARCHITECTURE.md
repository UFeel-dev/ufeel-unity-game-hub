# Architecture

> [<- Back to README](README.md)

The UFeel Unity Game Hub is a Unity project demonstrating the **UFeel** native library (emotions, eye tracking, hand tracking, body tracking, speech to text, heart rate).

```mermaid
graph TD
    Game[Game scripts] -->|facades, rules| API[UFeelAPI - main thread]
    API -->|Latest snapshot| Session
    Screens[UFeelScreens - F1, F2, F3, F4] -->|calibrations, microphones, camera frames| API
    subgraph Core["Runtime/Core - UFeel.Core (engine-agnostic C# adapter)"]
        Session[UFeelSession - background thread] --> Processor[UFeelProcessor]
    end
    Processor -->|C ABI| Native[libufeel_wrapper.so + dependencies/]
    Native --> Devices[(Webcam, microphone, heart-rate source)]
```

## Package (`Packages/com.ufcorp.ufeel`)

Git submodule of the [ufeel-unity](https://github.com/UFeel-dev/ufeel-unity) repository. Change the package there. The hub requires the ufeel version in `UFeelVersion.Required` (`Assets/Common/Scripts/Platform/UFeelVersion.cs`): UFeel does not start with a package pinned to another version, and the startup check shows why.

| Path | Role |
| --- | --- |
| `Runtime/Core/` | C# adapter synced from the ufeel package (`Tools~/update-ufeel.sh`). Do not edit here, change it in the ufeel repo. |
| `Runtime/UFeelAPI.cs` | Unity host. Starts the session, loads the eye-tracking and emotion calibration profiles, evaluates rules in `Update`, disposes on quit. |
| `Runtime/Facades/` | `UFeelAPI.Emotion`, `.EyeTracking`, `.SpeechToText`, `.HeartRate` and `.CameraFeed` read the per-frame snapshot and keep the read features running. |
| `Runtime/CameraFeed/` | Copies the webcam frames for `UFeelAPI.CameraFeed` while capturing. |
| `Runtime/Plugins/Linux-x86_64/` | Native library, `dependencies/` (found through RUNPATH), `models/` and the licenses. |
| `Runtime/Plugins/Windows-x86_64/` | Native library with the DLLs it loads, `models/` and the licenses. |
| `Editor/` | Plugin import settings, the post-build step copying `models/` with the licenses to `StreamingAssets/UFeel` (and `dependencies/` on Linux), and the check that `UFEEL_VERSION` matches the C# adapter. |

## Threading

- Native calls run only on the session thread.
- Game code reads immutable snapshots and never blocks.
- Commands (calibrations, speech toggle, microphone selection) are queued through `UFeelSession.ExecuteAsync`.

## Project layout (`Assets`)

| Path | Role |
| --- | --- |
| `Hub/` | `GameHub` scene, the first-person lobby with the door carousel, room menu (mouse, keys, door number or eyes) and additive loading of the games. `Hub/Editor/` holds the carousel builder (**Tools > Game Hub > Carousel Builder**) and its `CarouselLayout.json`. |
| `Common/` | Code shared by the hub and the games: UI kit, pause menu, settings, UFeel screens, keyboard-layout-aware input, gaze direction, first-person controller, return to the hub, heart rate tempo, tags and scene names. `Common/Resources/Fonts` holds the Barlow Semi Condensed font assets, `Common/Resources/Audio/GameMixer` the audio mixer. |
| `Games/<Category>/<Game>/` | One folder per game (`Scenes`, `Scripts`, and the game's own `Prefabs`, `Materials`, `Audio`, `Sprites`, `Textures` or `Models`). |
| `Shared/` | Engine-free code shared with the Godot game hub (see [Shared code](#shared-code)): the pause menu, settings, key bindings and UFeel screens logic, `GameSettings`, scene flow, the hub door menu, carousel and stairs, menu keys, menu lists, gaze menus, UI layer widgets, painted icons, sound synths, speech matching, session recordings and the rules of every game. The engine side of each game only draws, plays sounds and reads the scene. The Godot hub copies it with `tools/update-shared.sh`. Tested by `tests/GameHub.Shared.Tests` (`dotnet test tests/GameHub.Shared.Tests`), with the coverage by area and file from `python3 tests/coverage.py`. |
| `Tests/` | Play mode test that loads every scene of the build and fails on any logged error. Run it from **Window > General > Test Runner**. |
| `ThirdParty/` | Imported packs and models, kept as distributed. |
| `Settings/` | URP assets and the Input System actions. |

## Assemblies

Each feature compiles into its own assembly, named after its root namespace. Game assemblies never reference each other.

| Assembly | Folder | References |
| --- | --- | --- |
| `GameHub.Common` | `Common/Scripts` | `UFeel`, `UFeel.Core`, Input System, TextMesh Pro, UI |
| `GameHub.Hub` | `Hub/Scripts` | `GameHub.Common`, `UFeel`, `UFeel.Core`, TextMesh Pro, UI |
| `GameHub.Hub.Editor` | `Hub/Editor` | `GameHub.Hub` |
| `GameHub.Shared` | `Shared` | None, no engine references |
| `GameHub.Tests` | `Tests` | `UFeel`, Test Framework |
| `GameHub.RhythmGame.Editor`, `GameHub.Survivor.Editor` | `Games/<Category>/<Game>/Editor` | Their game assembly |
| `GameHub.Maze`, `GameHub.Animals`, `GameHub.Car`, `GameHub.Survivor`, `GameHub.Horror`, `GameHub.RhythmGame`, `GameHub.EscapeRoom`, `GameHub.Fireflies`, `GameHub.Semaphore` | `Games/<Category>/<Game>/Scripts` | `GameHub.Common`, `UFeel`, `UFeel.Core`, `GameHub.Shared`, and UI, Input System or TextMesh Pro when used |

## Shared code

`Shared/` has no engine reference. It reaches the engine through these seams:

| Seam | Unity side | Provides |
| --- | --- | --- |
| `HubServices` | `UnityServices`, installed at startup | Preferences, clock and time scale, log, `UFeelAPI` (`IUFeel`), sounds and volumes, keys and bindings, display, scene flow |
| `IHubUi` | `UnityHubUi`, one per canvas | Scrims, list screens, key bars, tabs, icons, bold text, cursor |
| `IUFeelViews` | `UnityUFeelViews` | Camera panel, toast and the drawing of both calibrations |
| `IUiLayer` | `UnityUiLayer` | Boxes, texts, icons, menu lists and gaze markers placed in a 1080 px high space. `UiTable`, `UiButton` and `UiChipGrid` are built on them in `Shared/Common/UI/Layer` |
| `IDoorMenuView`, `IDoorStage` | `DoorSelectionManager` | Room menu drawing, carousel, doors and stairs |
| `IMenuListView` | `MenuList` | Rows under the pointer |
| `IMazeStage`, `IAnimalsStage`, `IEscapeStage` | `MazeManager`, `AnimalsManager`, `SpeechManager` | Player and objects of the scene, HUD |
| `IRhythmHost` | `RhythmGameManager` | Song playback, previews, metronome, lane keys, audio samples, backdrop |
| `ISurvivorCanvas`, `ISurvivorAudio`, `ISurvivorInput`, `ISurvivorUiBackend` | `Games/Mixed/Survivor/Scripts/Host` | Survivor drawing, sounds and music stems, mouse and screen conversions, screen layers |

The engine keeps the components that host the shared screens (`UFeelScreens` runs `UFeelOverlay`, `PauseMenu` runs `PauseScreen`, `SurvivorHost` runs `SurvivorWorld`), the UI kit, the drawing, the audio sources and the scenes. New engine-free logic goes in `Shared/`, with its tests.

## Scene flow

The hub loads a game additively when the player enters a door. A game whose root object is named `Root` is loaded 2 km from the hub and shown through the doorway until the player walks in. Until then `PlayerScene.Name` is `GameHub`, so the game should wait for it to change before starting, like the Escape Room. Otherwise the hub player and environment are hidden. Games return to the hub with `GameFlow.ReturnToHub()`, which reloads the `GameHub` scene and stops speech detection. `GameFlow` and `PlayerScene` are in `Shared/Common/Flow` and load scenes through `HubServices.Flow`. A door shows "In progress" when flagged so or when its scene is not in the build settings.

## Settings and audio

`GameSettings` saves the player settings in `PlayerPrefs` and applies them at startup. The master volume sets `AudioListener.volume`. The music and effects volumes set the `MusicVolume` and `EffectsVolume` parameters of `GameMixer`, so every audio source must output to its Music or Effects group. Set **Output** in the inspector, or call `GameAudio.Route` for sources created in code. `FirstPersonController` multiplies its sensitivity by `GameSettings.LookMultiplier`.

`GameSounds.Play(SoundCue)` plays shared menu and game cues from `Common/Resources/Audio/Cues`. `SceneMusic` loops `Common/Resources/Music/<active scene>` when it exists, crossfades on scene changes, and keeps the hub track while a room is only previewed through a door (`PlayerScene`). `FirstPersonController` plays footsteps from `Common/Resources/Audio/Steps/<scene>`, or `Default`. `MenuList` plays the menu cues itself unless `PlaysSounds` is false. The cues, music and footsteps are baked by **Tools > Common > Bake Sounds** from `SynthCatalog`. The synths are in `Shared/Common/Synth`.

## Input

Gameplay keys go through `KeyBinds` (`KeyAction`, saved in `PlayerPrefs`), never hardcoded keys. Menu keys (arrows, Enter, Esc) are fixed in `MenuKeys`. Bindings are key positions. `KeyLayout` names them for the current layout (from the X11 keymap in Linux builds, where the Input System only reports US names). `MenuKeys.Back()` and `MenuKeys.Pause()` consume Escape for the frame. Menus handle it first, and `PauseMenu` runs last and opens only if Escape is unused and no UI holds focus. Gamepads go through `PadInput` with the fixed layout of `PadBindings`, which `KeyBinds`, `LayoutInput` and `MenuKeys` read next to the keys. B goes back in menus but does not pause, since it jumps in the hub. **+** pauses and goes back, like Esc. Key bars take `HintKey`s, labelled for the device used last (`PadInput.IsActive`) and rebuilt when it changes. On a gamepad, `HintCap` draws arrow keys as a stick, lanes as a D-pad, and L/R/ZL/ZR as shoulder and trigger caps. `KeyBinds.Label` follows it too, and `KeyBinds.Version` changes with it. A `MenuList` whose `AllowBack` is false lets Escape through.

`HandControl` (`Shared/Common/Input`) points and pinches in every `MenuList` while hand control is on. It takes over from the mouse when a hand wakes it, and the mouse takes over again when it moves. A game that reads the hands itself calls `HandControl.Require` to keep the pointer active with the setting off, and `HandControl.Release` when it ends.

`EyeControl` (`Shared/Common/Input`) does the same with the gaze. A menu calls `Listen`, a room that can pause calls `MenuKeys.PauseGesture`, which reads only a held fist or closed eyes. A game that gives these another meaning calls `Reserve` on `HandControl` or `EyeControl`.

`DoorWalk` (`Shared/Hub`) decides the way from anywhere in the hub into a room, and `RoomWalk` applies it to the player. A room with a place to reach sets `RoomArrival.Target`.

## UI

| Component | Role |
| --- | --- |
| `Theme` | Text sizes, margins and colours |
| `UiKit` | `UiKit.Shared` with generated sprites, Barlow fonts, factories for rects, images, texts and edge shades |
| `UiCanvas` | Screen-space canvas at 1920x1080, with the sort orders of the hub, games, pause menu and UFeel screens |
| `UiLayout` | Anchoring helpers |
| `UiFocus`, `MenuCover` | The open menu that receives the input. Menus below it ignore the keys and hide their list and key bar, the player locks the cursor only while no menu is open, and canvases below the pause menu fade out |
| `MenuList`, `ListScreen` | Animated list with keyboard, mouse and wheel input, and a titled list screen with an optional header |
| `TabStrip` | Tabs switched with Tab, Shift+Tab or a click, used by the settings |
| `KeyBar`, `KeyHint` | Key hints at the bottom of the screen, clickable |
| `GazeDwell`, `DoubleBlink`, `GazeMenuInput`, `GazeMarker` | Gaze held to one side for a moment as a step, eye control of a menu that ignores drift (a glance to a side and back steps, a double blink selects, eyes closed for 1.5 s go back) and the ring showing the gaze, filled with the progress (all but `GazeMarker` are in `Shared/Common/Input`) |
| `SliderView`, `MeterView`, `StatView`, `LineGraph` | Slider, read-only bar, value with a caption, line chart |
| `Scrim`, `Toast`, `TitleCard`, `Fader` | Dimmed background, short message, large centred title, fade |
| `WorldText` | Applies the font and a theme colour to 3D TextMesh Pro texts |
| `UnityUiLayer` | `IUiLayer` over the kit, for the screens and widgets in `Shared` |

| Screen | Owner |
| --- | --- |
| Room menu (categories, then rooms) and hub key hints | `DoorSelectionManager`, `DoorPicker` (`Hub`) |
| Pause menu (Esc) and its settings, with controls, both calibrations and the emotion calibration reset | `PauseMenu` running `PauseScreen`, `SettingsPanel`, `ControlsPanel` |
| Privacy screen (first launch), startup check (after it, F5), camera feedback and readings (F1), emotion calibration (F2), eye-tracking calibration (F3), microphone (F4) | `UFeelScreens`, created at startup, running `UFeelOverlay`. Calibration screens pause the game time while shown. |
| Game HUDs | `AnimalsHud`, `MazeHud`, `CarHud`, `SpeechManager`, `RhythmStage` (`Shared/RhythmGame/Presentation`) |
| Maze level select | `MazeLevelMenu` |
| Hand pointer and camera view of the hands | `HandControlView` |
| Fireflies menus and HUD | `FirefliesMenu`, `FirefliesGame` (`Shared/Fireflies`) |
| Semaphore menus and HUD | `SemaphoreMenu`, `SemaphoreGame` (`Shared/Semaphore`) |
| Survivor menus, HUD and screens | `SurvivorUi` (`Shared/Survivor/UI`) |

**See also:** [API Reference](Packages/com.ufcorp.ufeel/Runtime/API.md)

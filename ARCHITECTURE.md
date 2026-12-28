# Architecture

> [<- Back to README](README.md)

The hub is a lobby that loads nine games. The rules, menus and most screens are plain C# in `Assets/Shared`, used by both the Unity and Godot hubs. The drawing, the sounds and the scenes are on the Unity side. The camera, the microphone and the heart rate come from the UFeel package.

```mermaid
graph TD
    Shared[Shared - rules, menus, screens] -->|interfaces| Engine[Unity side - scenes, drawing, sounds]
    Shared -->|HubServices.UFeel| API[UFeelAPI - main thread]
    Engine --> API
    API -->|latest snapshot| Session[UFeelSession - background thread]
    Session -->|C ABI| Native[ufeel native library]
    Native --> Devices[(Webcam, microphone, heart rate)]
```

## Folders

| Path | Content |
| --- | --- |
| `Assets/Hub` | The lobby scene, its doors and stairs, and the loading of the games. **Tools > Game Hub > Carousel Builder** places the doors |
| `Assets/Common` | The Unity side shared by the hub and the games: UI kit, input, settings, player, sounds |
| `Assets/Games/<Category>/<Game>` | One folder per game, with its scenes, scripts and assets |
| `Assets/Shared` | The code shared with the Godot hub |
| `Assets/Tests` | Play mode tests |
| `Assets/ThirdParty` | Fonts and models of other authors, kept as distributed |
| `Assets/Settings` | Render pipeline and Input System settings |
| `tests` | Tests, analyzers and coverage of the shared code, without Unity |

Each feature has its own assembly, named after its namespace, such as `GameHub.Hub` or `GameHub.Maze`. Editor tools are in assemblies ending in `.Editor`. The assemblies of two games never reference each other, and `GameHub.Shared` has no engine reference.

## Shared code

`Assets/Shared` never names an engine type. It reaches the engine through these interfaces.

| Interface | Unity side | Provides |
| --- | --- | --- |
| `HubServices` | `UnityServices`, installed at startup | Preferences, clock, log, UFeel, sounds, keys, display, scene loading |
| `IHubUi` | `UnityHubUi`, one per canvas | Scrims, list screens, key bars, tabs, icons, cursor |
| `IUFeelViews` | `UnityUFeelViews` | Camera panel, toast and the drawing of both calibrations |
| `IUiLayer` | `UnityUiLayer` | Boxes, texts, icons, menu lists and drawn meshes in a space 1080 px high |
| `IUiCanvas` | `UnityUiMeshCanvas` | Drawing of the Survivor world |
| `IDoorMenuView`, `IDoorStage` | `DoorSelectionManager` | Room menu, carousel, doors and stairs |
| `IMenuListView` | `MenuList` | Rows under the pointer |
| `IMazeStage`, `IAnimalsStage`, `IEscapeStage`, `IHushStage` | `MazeManager`, `AnimalsManager`, `SpeechManager`, `HorrorHost` | Player and objects of the scene |
| `IRhythmHost` | `RhythmGameManager` | Song playback, metronome, lane keys, audio samples |
| `ISurvivorAudio`, `ISurvivorInput`, `ISurvivorUiBackend` | `Games/Mixed/Survivor/Scripts/Host` | Sounds and music, mouse, screen layers |

New rules go in `Assets/Shared`, with tests in `tests/GameHub.Shared.Tests`. The code must compile with C# 9 for Unity and pass the analyzers of the Godot hub, which copies it with its `tools/update-shared.sh`.

## UFeel

`Packages/com.ufcorp.ufeel` is a submodule of [ufeel-unity](https://github.com/UFeel-dev/ufeel-unity). What a game can read is in its [API reference](Packages/com.ufcorp.ufeel/Runtime/API.md).

- The hub needs the exact ufeel version named in `UFeelVersion.Required` (`Assets/Common/Scripts/Platform/UFeelVersion.cs`). With another one, UFeel does not start and the startup check says why.
- Native calls run on the session thread only. Games read a snapshot and never wait.
- Calibrations and device changes are queued with `UFeelSession.ExecuteAsync`.
- A sensor runs only while something reads it. `CameraCapture` counts who needs the camera picture.

## From the hub to a game

1. The hub loads the scene of the game next to its own when the player opens the door.
2. A game whose root object is named `Root` is a room. It is placed 2 km away and seen through the doorway until the player walks in. Any other game replaces the hub at once.
3. Until the player is inside, `PlayerScene.Name` stays `GameHub`. A room waits for it to change before it starts, like Escape Room.
4. `GameFlow.ReturnToHub()` brings the lobby back and stops the speech detection.

`DoorWalk` finds the way into a room for a player who uses no keyboard, and `RoomWalk` moves the player along it. A room with a place to reach, such as the seat of the car, sets `RoomArrival.Target`.

`LobbyView` draws the lobby on the mesh that a room sets in `HubView.Screen`, like the finish door of Car.

A door shows "In progress" when it is marked so, or when its scene is not in the build settings.

## Add a game

1. Create `Assets/Games/<Category>/<Game>` with the scene, and an assembly that references `GameHub.Shared` and `GameHub.Common`.
2. Put the rules and the screens in `Assets/Shared/<Game>`, with their tests in `tests/GameHub.Shared.Tests`.
3. Add the scene to the build settings.
4. Set it as the **Target Scene** of a door in **Tools > Game Hub > Carousel Builder**.
5. Describe the game in `Documentation/<Category>/<Game>/README.md` and in the main [README](README.md).

## Time and menus

- `UiFocus` knows the open menus. Only the top one reads the input, and the ones below hide their list and key bar.
- The pause menu, the calibrations and every UFeel panel but the camera one stop the game time outside the hub.
- `MenuKeys.Back()` and `MenuKeys.Pause()` use up Escape for the frame. The pause menu runs last, so it opens only when nothing else used it.

`UFeelOverlay` runs the privacy screen, the startup check, the panels and the calibrations.

## Input

- Game keys go through `KeyBinds` and a `KeyAction`, never a fixed key. A binding is a position on the keyboard, and `KeyLayout` names it for the current layout.
- Menu keys (arrows, Enter, Esc) are fixed in `MenuKeys`.
- Gamepad buttons are fixed in `PadBindings`. `KeyBinds` and `MenuKeys` read them next to the keys.
- `KeyBinds.Label` and the key bars name the device used last. `KeyBinds.Version` changes when a label may have changed.
- `HandControl` and `EyeControl` drive every `MenuList`. A game that reads the hands itself calls `HandControl.Require`, then `Release`. A game that gives a fist or closed eyes another meaning calls `Reserve`.

## Settings and sound

- `GameSettings` applies the settings saved in `PlayerPrefs`.
- Every audio source goes through the Music or Effects group of `GameMixer`, set as its **Output** or with `GameAudio.Route`. A source outside both ignores the volume settings.
- `GameSounds.Play(SoundCue)` plays the shared cues. `MenuList` plays the menu ones itself unless `PlaysSounds` is false.
- `SceneMusic` plays `Common/Resources/Music/<scene>` when it exists. `FirstPersonController` plays the steps in `Common/Resources/Audio/Steps/<scene>`, or `Default`.
- The cues, music and steps are generated by the code in `Assets/Shared/Common/Synth` and saved by **Tools > Common > Bake Sounds**. The hub, Maze, Survivor and Horror have their own **Bake Sounds** in **Tools**.

## Interface

The kit is in `Assets/Common/Scripts/UI/Kit`, and all UI is built in code.

| Class | Role |
| --- | --- |
| `Theme` | Text sizes, margins and colors |
| `UiKit` | Fonts, sprites, and factories for texts and images |
| `UiCanvas` | A canvas, with the order of the hub, games, pause menu and UFeel screens |
| `UnityUiLayer` | `IUiLayer`, for the shared screens |
| `MenuList`, `ListScreen`, `TabStrip` | Lists and tabs, for the keyboard, mouse, gamepad, eyes and hands |
| `KeyBar`, `KeyHint` | Clickable key hints at the bottom of the screen |
| `Scrim`, `Toast`, `TitleCard`, `Fader` | Dimmed background, short message, large title, fade |
| `GazeMarker` | Ring that shows the gaze |
| `WorldText` | Font and color of the texts in the 3D scene |

| Screen | Class |
| --- | --- |
| Room menu and hub key hints | `DoorMenu`, shown by `DoorSelectionManager` and `DoorPicker` |
| Pause menu, settings and controls | `PauseScreen`, `SettingsPanel` and `ControlsPanel`, run by `PauseMenu` |
| Privacy, startup check, F1 to F5 panels and calibrations | `UFeelOverlay`, run by `UFeelScreens` |
| Maze | `MazeLevelMenu`, `MazeHud` |
| Animals, Car, Escape Room | `AnimalsHud`, `CarHud`, `EscapeHud` |
| Fireflies, Semaphore | `FirefliesGame`, `SemaphoreGame` |
| Rhythm Game | `RhythmStage`, `RhythmHud` |
| Survivor | `SurvivorUi` |
| Hush | `HushHud`, `HushOptionsScreen`, `HushEndScreen` |

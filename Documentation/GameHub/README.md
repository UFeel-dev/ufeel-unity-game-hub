# Game Hub

> [<- Back to README](../../README.md)

Unity project showcasing the [UFeel](../../Packages/com.ufcorp.ufeel) biometric input package through a hub of small games.

![Game Hub](../Assets/game_hub.png)

## Features

- First-person hub with a door carousel leading to each game
- Room menu with one sub-menu per category, driven by the mouse, the arrow keys, the door number, the eyes or a hand
- Games driven by emotion detection, eye tracking, hand tracking, body tracking, speech to text and heart rate
- Additive scene loading, one assembly per game
- Round room with textures, floating dust and a coloured light above each room door (`Assets/Hub/Prefabs/HubRoom.prefab`)
- The selected door stops halfway down and a staircase rises up to it, the room behind is shown through the doorway
- Carousel sounds in `Assets/Hub/Audio` (regenerate them with **Tools > Hub > Bake Sounds**), and a welcome screen on first launch

## Technologies

- Unity 6000.0.58f2 (URP)
- UFeel (emotion detection, eye tracking, hand tracking, body tracking and speech to text through the webcam and microphone, heart rate through a Bluetooth strap or watch, the watch app or a sensor)
- C#, Unity Physics and the Input System

## Keyboard shortcuts

Defaults below. Every key except Esc, Enter, arrows, digits and Backspace can be rebound in **Pause > Settings > Controls > Key bindings**, one tab per game. Binding a key already in use swaps the two. Keys are physical positions (WASD on QWERTY is ZQSD on AZERTY).

| Key | Action |
| --- | --- |
| **WASD / ZQSD / Arrow keys** | Move around |
| **Mouse** | Look around |
| **E** | Enter the door in front of you |
| **N** | Toggle eye control of the list menus. Glance at a side of the screen and back to change selection, blink twice or close your eyes for 1 s to select, close them for 3 s to go back. In a room, close them for 1.5 s to pause |
| **X** | Toggle hand control of every menu. Hold an open hand up to start, point with the palm, pinch to select, pinch and move to scroll or change a value, close the fist to go back or to pause in a room. The bottom right corner shows the hand and where to move it |
| **F** | Toggle faster carousel rotation |
| **T** | Toggle the flashlight (intensity is in the settings) |
| **Tab** | Toggle between looking around and using the menus |
| **0-9**, **Enter** | Go to the door with this number |
| **Esc** | Back in the room menu, otherwise toggle the pause menu and its settings (audio, microphone and speech language, display, controls and key bindings, calibrations) |
| **F1** | Camera feedback and debug data |
| **F2** | Emotion calibration |
| **F3** | Eye-tracking calibration |
| **F4** | Microphone selector |
| **F5** | Startup check (opens by itself at the first launch) |

## Without the keyboard

Eye control and hand control stay on at the next launch. Picking a room with either one walks up the stairs, opens the door and goes in, up to the driver's seat in the Car. Any movement key takes over.

| Room | Keyboard still needed |
| --- | --- |
| Car, Animals, Fireflies, Semaphore, Escape Room | No |
| Survivor | For the menus, with eye control alone |
| Maze, Hush | To walk |
| Rhythm Game | To play |

Closed eyes do not pause Hush, and a fist does not pause a round of Fireflies or Semaphore, since these games use them.

## Gamepad

The layout is fixed and follows the printed labels: on Nintendo Switch pads A is the right button, on Xbox pads the bottom one. On-screen hints show the buttons of the device used last, and keys with no button, such as 0-9, on both. **Pause > Settings > Controls > Key bindings** shows the button of each action next to its key. Names below are the Switch ones (LB, RB, LT, RT, Select and Start on Xbox). Unity knows the wired PowerA NSW controller as a joystick only, so `SwitchPadLayouts` turns it into a gamepad. Another wired Switch pad needs the same mapping there.

| Button | Action |
| --- | --- |
| **Left stick, D-pad** | Move around, move in menus |
| **Right stick** | Look around |
| **A** | Confirm, enter the door in front of you |
| **B** | Back in menus, jump in the hub |
| **Y** | Toggle the flashlight, options and clear a key (Rhythm Game) |
| **X** | Fast carousel (hub), level select (Maze), hint (Escape Room), back on the wheels (Car), retry and reset (Rhythm Game) |
| **R** | Eye control (hub), eye driving mode (Car), listen again (Escape Room), voice input (Survivor) |
| **L** | Hand control (hub) |
| **L, R** | Previous and next tab in the settings |
| **ZL** | Hold for fine steps in menus, brake in the Car |
| **ZR** | Accelerate in the Car |
| **-** | Toggle between looking around and using the menus |
| **+** | Pause menu, back in menus, stop the audio offset test (Rhythm Game) |
| **D-pad left and right, Y, A** | The four lanes of the Rhythm Game (X and B on Xbox) |

## Documentation

| Document | Description |
| --- | --- |
| [Scene Reference](Scenes.md) | Scene-by-scene breakdown |
| [Testing & Debugging](TestingTips.md) | Testing and debugging guide |
| [API Reference](../../Packages/com.ufcorp.ufeel/Runtime/API.md) | UFeel Unity API |

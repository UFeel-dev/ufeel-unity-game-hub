# Controls

> [<- Back to README](../../README.md)

The console in front of you lists the rooms and has a keypad. Aim at a room and press **E**, climb the stairs to its door and press **E** again. You can use the keyboard, a gamepad, your eyes or a hand.

To skip the walk, press **Enter now** on the console, or **Q** from anywhere in the hub.

## Keyboard

These are the default keys. **Settings > Controls > Key bindings** changes them, with one tab per game, and choosing a key already in use swaps the two. Keys keep their position on the keyboard, so WASD becomes ZQSD on AZERTY.

| Key | Action |
| --- | --- |
| **WASD**, arrows | Move |
| **Mouse** | Look around |
| **Space** | Jump |
| **E**, left click | Press what you aim at on the console |
| **E** | Enter the door in front of you |
| **Q** | Enter the chosen room without walking |
| **Tab** | Switch between looking around and using the menus |
| **0-9**, then **Enter** | Go to the door with this number |
| **F** | Turn the doors faster |
| **T** | Flashlight |
| **N** | Eye control |
| **X** | Hand control |
| **Esc** | Go back, or open the pause menu |
| **F1** | Camera picture and readings |
| **F2** | Emotion calibration |
| **F3** | Eye-tracking calibration |
| **F4** | Microphone |
| **F5** | Startup check, opens by itself at the first launch |

Esc, Enter, Backspace, the arrows, the digits and the debug key **F9** cannot be changed. Each game page lists its own keys.

## Eye control

Press **N**. In a menu:

- Glance at one side of the screen and back to move the selection.
- Blink twice to select.
- Close your eyes for 1.5 s to go back.

In a room, closing your eyes for 1.5 s pauses the game.

## Hand control

Press **X** and hold an open hand up. The bottom right corner shows the hand and where to move it.

- Point with the palm.
- Pinch to select. Pinch and move to scroll or change a value.
- Close the fist to go back. In a room, hold it to pause.

## Without the keyboard

Eye and hand control stay on at the next launch. When you pick a room with either one, the player climbs the stairs, opens the door and goes in, up to the driver's seat in Car. Any movement key takes over.

| Room | Keyboard still needed |
| --- | --- |
| Car, Animals, Fireflies, Semaphore, Escape Room | No |
| Survivor | For the menus, with eye control alone |
| Maze, Hush | To walk |
| Rhythm Game | To play |

Closed eyes do not pause Hush, and a fist does not pause Semaphore, since these games use them. Fireflies pauses on a fist of either hand held for 1 second.

## Gamepad

The buttons cannot be changed. They follow the printed labels, so A is on the right on a Nintendo Switch pad and at the bottom on an Xbox pad. The hints on screen show the device you used last, and **Key bindings** shows the button of each action.

| Switch | Xbox | Action |
| --- | --- | --- |
| **Left stick**, **D-pad** | same | Move, in rooms and in menus |
| **Right stick** | same | Look around |
| **A** | **A** | Confirm, press what you aim at on the console, enter the door in front of you |
| **B** | **B** | Go back in menus, jump in the hub |
| **Y** | **Y** | Flashlight. Options and clear a key in Rhythm Game |
| **X** | **X** | Faster doors in the hub, level select in Maze, hint in Escape Room, back on the wheels in Car, retry in Rhythm Game |
| **R** | **RB** | Eye control in the hub, driving mode in Car, listen again in Escape Room, voice input in Survivor |
| **L** | **LB** | Hand control in the hub |
| **L**, **R** | **LB**, **RB** | Change tab in the settings |
| **ZL** | **LT** | Brake in Car, fine steps in menus |
| **ZR** | **RT** | Enter the chosen room without walking in the hub, accelerate in Car |
| **-** | **Select** | Switch between looking around and using the menus |
| **+** | **Start** | Pause menu, go back in menus |
| **D-pad** left and right, **Y**, **A** | **D-pad** left and right, **X**, **B** | Lanes of Rhythm Game |

Unity sees the wired PowerA Switch controller as a joystick, so `SwitchPadLayouts` turns it into a gamepad. Another wired Switch pad needs the same mapping there.

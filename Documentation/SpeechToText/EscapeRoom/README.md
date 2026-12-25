# Escape Room

> [<- Back to README](../../../README.md)

![Escape Room](../../Assets/escape_room.png)

You are locked in, and the room obeys your voice. Say what to do with the objects around you, in the right order, to open the door.

Say a full command in one breath, with an action and an object, such as "allume la lumière" or "turn on the light". **Settings > Audio > Speech language** switches between French and English.

The clues are in the room, on a note, on the shutters, in the open book under purple light, and on the screen.

Six objects lead to the exit, and the trail on screen shows how far you are. The end screen shows the time spent on each.

| Key | Action |
| --- | --- |
| **H** | Hint |
| **V** | Listen again |

`SpeechManager` runs the scene. The rules and the accepted phrases are in `Assets/Shared/EscapeRoom`.

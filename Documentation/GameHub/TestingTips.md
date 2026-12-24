# Testing and troubleshooting

> [<- Back to README](../../README.md)

## Something does not work

Press **F5** first. The startup check tests the camera, face, lighting, microphone and heart rate, and says how to fix each one.

| Problem | What to do |
| --- | --- |
| The camera stays black | Close the other programs that use it, such as a video call, or choose another one in **Settings > Sensors** |
| An emotion is not recognized | Light your face from the front, keep it fully in view, then press **F2** to calibrate. **Settings > Sensors > Reset emotion calibration** undoes it |
| The gaze is off | Same light and position, then press **F3** to calibrate |
| Speech is not heard | Press **F4** to choose the microphone, and check the language in **Settings > Audio** |
| No heart rate from a strap or watch | Pair it in the Bluetooth settings of the computer. A watch must also broadcast its heart rate ([details](https://github.com/UFeel-dev/ufeel/blob/main/docs/heart-rate.md#bluetooth-strap-or-watch)) |
| No heart rate from the UFeel watch app | Enter the code shown in **Settings > Sensors > Watch code**, with both devices on the same Wi-Fi |
| The game is slow | Set **Settings > Display > Performance mode** to Light. Tracking then updates about half as often, so a quick blink can be missed |
| A door says "In progress" | Its game is marked as in progress, or its scene is missing from the build settings |
| A spell is not cast in Survivor | Say its whole name in one breath, close to the microphone |
| Spells cast on their own in Survivor | The microphone hears the game, so use a headset |

## Test by hand

The automated tests use no camera, microphone or sensor, so try these before a release. Open `Assets/Hub/Scenes/GameHub.unity` and press Play.

1. **First launch**: accept the privacy screen, read the startup check, and close the welcome screen.
2. **Maze**: enter Level 1 and show the emotion of the outlined door. The fog clears after about two seconds.
3. **Car**: walk into the car. Look far left and right to turn, look at the bottom of the screen to brake, blink twice to stop.
4. **Escape Room**: say "allume la lumière", or "turn on the light" in English.
5. **Survivor**: start a run, say a spell shown on screen, and pick a level-up card by saying its name.
6. **Fireflies and Semaphore**: play a round without touching the mouse.
7. **Rhythm Game and Hush**: play with a heart-rate source connected.
8. **Eye control**: press **N**, pick **Car** without the keyboard, close your eyes for 1.5 s to pause, then return to the lobby.
9. **Hand control**: press **X**, pick **Escape Room** with a pinch, and hold a fist to pause.
10. **Unplugged devices**: unplug and plug the camera and the microphone back. Both work again without a restart.

Try the emotions and the tracking with several people, and go back to a neutral face between two expressions.

The debug options of [Hush](../Mixed/Horror/README.md#debug) and [Survivor](../Mixed/Survivor/README.md#debug-menu) reach any moment of the game directly. `--ufeel-video <path>` plays a video instead of the camera.

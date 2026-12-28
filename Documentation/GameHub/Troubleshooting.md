# Troubleshooting

> [<- Back to README](../../README.md)

Press **F5** first. The startup check tests the camera, face, lighting, microphone and heart rate, and says how to fix each one. It opens by itself at the first launch only, and at every launch once **Hide at startup** is unticked.

| Problem | What to do |
| --- | --- |
| The camera stays black | Close the other programs that use it, such as a video call, or choose another one in **Settings > Sensors** |
| An emotion is not recognized | Light your face from the front, keep it fully in view, then press **F2** to calibrate. **Settings > Sensors > Reset emotion calibration** undoes it |
| The gaze is off | Same light and position, then press **F3** to calibrate. In Car, **G** switches to the direction mode, which needs less precision |
| Speech is not heard | Press **F4** to choose the microphone, and check the language in **Settings > Audio** |
| No heart rate from a strap or watch | Pair it in the Bluetooth settings of the computer. A watch must also broadcast its heart rate ([details](https://github.com/UFeel-dev/ufeel/blob/main/docs/heart-rate.md#bluetooth-strap-or-watch)) |
| No heart rate from the UFeel watch app | Enter the code shown in **Settings > Sensors > Watch code**, which is not the one of another game. Keep both devices on the same Wi-Fi, and allow UDP port 9999 in the firewall ([details](https://github.com/UFeel-dev/ufeel/blob/main/docs/heart-rate.md#smartwatch-app)) |
| The game is slow | Set **Settings > Display > Performance mode** to Light. Tracking then updates about half as often, so a quick blink can be missed |
| A door says "In progress" | Its game is marked as in progress, or its scene is missing from the build settings |
| A spell is not cast in Survivor | Say its whole name in one breath, close to the microphone. The Voice tab of the [debug menu](../Mixed/Survivor/README.md#debug-menu) shows the words heard and why a spell was refused |
| Spells cast on their own in Survivor | The microphone hears the game, so use a headset, or raise the minimum peak level in the same Voice tab |

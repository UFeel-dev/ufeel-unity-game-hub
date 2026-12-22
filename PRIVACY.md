# Privacy

> [<- Back to README](README.md)

The games read the camera, the microphone and a heart-rate source (Bluetooth strap or watch, watch app or sensor) to react to emotions, gaze, hands, body, voice and pulse.

- Nothing is opened before the player accepts the privacy screen shown at the first launch. **Settings > Sensors > Privacy** shows it again, and declining quits the game.
- Every image, sound and reading is processed on the computer by the [UFeel](https://github.com/UFeel-dev/ufeel) library. None is sent. No image, sound or measurement is stored.
- Face recognition is off until the player turns it on in **Settings > Sensors > Players**. The face of a player who presses **Remember me** is stored as numbers (`~/.local/share/UFeel/people-v1.txt`), without a picture. **Forget** removes it with the player's name and calibrations, and declining the privacy screen removes everyone.
- Stored on the computer: the calibration profiles (`~/.local/share/UFeel/`), the selected camera, microphone and speech language, the consent and the watch pairing code (game settings).
- The watch app sends the heart rate over the local Wi-Fi in plain text, with the pairing code shown by the game.

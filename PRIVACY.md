# Privacy

> [<- Back to README](README.md)

The games read the camera, the microphone and a heart-rate source (watch app or sensor) to react to emotions, gaze, voice and pulse.

- Nothing is opened before the player accepts the privacy screen shown at the first launch. **Settings > Sensors > Privacy** shows it again, and declining quits the game.
- Every image, sound and reading is processed on the computer by the [UFeel](https://github.com/UFeel-dev/ufeel) library. None is sent. No image or sound is stored.
- Measurements (emotion probabilities, gaze, blinks, heart rate) are stored only when **Settings > Sensors > Record sessions** is on, in the `Sessions` folder of the game data (`~/.config/unity3d/<company>/<product>/Sessions` on Linux).
- Stored on the computer: the calibration profiles (`~/.local/share/UFeel/`), the selected microphone, the consent and the watch pairing code (game settings).
- The watch sends the heart rate over the local Wi-Fi in plain text, with the pairing code shown by the game.

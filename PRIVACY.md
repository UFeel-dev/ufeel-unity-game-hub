# Privacy

> [<- Back to README](README.md)

The games read the camera, the microphone and a heart-rate source to follow your emotions, gaze, hands, body, voice and pulse. The [UFeel](https://github.com/UFeel-dev/ufeel) library processes all of it on your computer and sends nothing.

- Nothing opens before you accept the privacy screen shown at the first launch. **Settings > Sensors > Privacy** shows it again, and declining quits the game.
- No picture, sound or heart-rate history is stored.
- The UFeel watch app sends the heart rate to the game over the local Wi-Fi, unencrypted, with the pairing code the game shows.

## What is stored

In the UFeel folder, `~/.local/share/UFeel/` on Linux and `%LOCALAPPDATA%\UFeel` on Windows, shared by every game that uses UFeel:

- the emotion and eye-tracking calibrations
- the players who asked to be remembered

In the game settings, `~/.config/unity3d/UFCorp/UFeelGameHub` on Linux and the registry key `HKEY_CURRENT_USER\Software\UFCorp\UFeelGameHub` on Windows:

- your consent, and the camera, microphone and speech language you chose
- the pairing code of the watch
- the volumes, display options and key bindings
- the progress and best scores
- the resting heart rate of Rhythm Game, as one number

## Remove your data

- **Settings > Sensors** resets the emotion calibration and forgets the remembered players.
- Declining the privacy screen removes your consent and every remembered player. The calibrations and the other settings stay.
- Delete the two places above to remove everything, for every game that uses UFeel.

## Face recognition

It is off until you turn it on in **Settings > Sensors > Players**. When you press **Remember me**, your face is stored as a list of numbers, without a picture. **Forget** removes it with your name and calibrations, and declining the privacy screen removes everyone.

## Children

Let a parent or guardian read the privacy screen and answer it for a child.

## Contact

Questions about privacy go to [ufeel.dev@gmail.com](mailto:ufeel.dev@gmail.com).

# Testing & Debugging

> [<- Game Hub](README.md)

## General Requirements

- A working webcam with permissions granted (may be requested on first launch).
- No other application using the webcam, such as Zoom or Teams.

## Emotion Detection Scene

### Testing Steps for Emotion Detection

- From the hub, enter the **Maze** door and pick **Level 1**.
- The camera feed should activate automatically.
- Walk towards a fog door. The closest one is outlined. Show the emotion written on it (**Happy** or **Surprised** in Level 1).
- After about two seconds the fog clears and you can walk through.

### Troubleshooting Emotion Detection

- **Emotion not recognized?**
  - Check for sufficient front-facing light.
  - Ensure your face is fully visible in the webcam's field of view.
  - Press **F2** to calibrate the emotions to your face. Act each emotion shown on screen for a few seconds (about one minute in total). The profile is saved and reloaded at the next launch. **Settings > Sensors > Reset emotion calibration** returns to the general model.

## Eye Tracking Scene

### Testing Steps for Eye Tracking

- From the hub, enter the **Car** door and walk into the vehicle.
- Look higher on the screen to drive, left or right to steer, lower to reverse. The ring follows the gaze.
- Blink twice to stop the car, and twice again to drive.
- Press **G** to switch to the direction mode, and **F3** to calibrate eye tracking if the gaze range feels too narrow.

### Troubleshooting Eye Tracking

- **Eye tracking not precise enough?**
  - Check for sufficient front-facing light.
  - Ensure your face is fully visible in the webcam's field of view.

## Game Hub (`GameHub`)

### Testing Steps for the Game Hub

- Open `Assets/Hub/Scenes/GameHub.unity` and press Play.
- Use the carousel to enter each game, then come back through the pause menu (**Esc**, then the lobby button).
- Return to the hub between tests to check that transitions keep the webcam available.
- Press **N**, glance right until **Eye tracking** shows, blink twice, then do it again on **Car**. The player walks to the car and sits in it.
- Close your eyes for 1.5 s to pause, glance right to **Lobby** and blink twice.
- Press **X**, hold an open hand up, then pinch **Speech to text** and **Escape Room**. Inside, open your hand and hold a fist to pause.
- Press a movement key during a walk. The player takes over.

### Troubleshooting the Game Hub

- **Camera, microphone or heart rate not working?**
  - Press **F5** (or **Settings > Sensors > Startup check**) to check the camera, face, lighting, microphone and heart rate, each with its fix.
  - It opens by itself at the first launch only. Untick **Hide at startup** in it to see it at every launch.
- **No heart rate?**
  - A Bluetooth strap or watch must be paired in the system Bluetooth settings. A watch needs its built-in heart-rate broadcast turned on, or a heart-rate broadcast app from its store ([details](https://github.com/UFeel-dev/ufeel/blob/main/docs/heart-rate.md#bluetooth-strap-or-watch)).
  - The UFeel watch app needs the code from **Settings > Sensors > Watch code**.
- **The game is not smooth?**
  - Set **Settings > Display > Performance mode** to Light. Hand, body and eye tracking then update about half as often, so quick blinks can be missed.
- **A door shows "In progress"?**
  - Its game is flagged as in progress, or its scene is missing from the build settings.

## Survivor

### Testing Steps for Survivor

- From the hub, enter the **Survivor** door, pick **Stage** then **Start**.
- Say a spell name shown on the HUD, such as "fireball" in English or "boule de feu" in French. It casts once per utterance.
- On a level-up, say a card's name, then the choose word.
- Leave the mouse still where a card appears. The card is selected as soon as the level-up opens.
- Walk in one direction for a minute. The floor never ends and enemies keep coming.
- **F9** opens the debug menu in the editor or a development build. Its Voice tab shows what each utterance did.

### Troubleshooting Survivor

- **A spell is not cast?** Say its whole name in one breath, close to the microphone. The Voice overlay shows the heard words with their confidence and the reason for a rejection. Lower the confidence thresholds in the Voice tab if needed.
- **Spells cast on their own?** Game sounds may reach the microphone. Use a headset, or raise the minimum peak level in the Voice tab.
- **Frame drops?** Start the player with `--survivor-benchmark` and compare its frame times.
- **A screen looks wrong?** Start the player with `--survivor-preview=<screen>`, for example `--survivor-preview=shop`, and enter the Survivor door. The screen opens directly without saving.

## Tips

### Recommended Testing Practices

- Always test with a neutral face between expressions to avoid emotion confusion.
- Vary your facial expression intensity to check threshold tuning.
- Test with multiple people to evaluate detection robustness.

**See also:** [Scene Reference](Scenes.md) | [API Reference](../../Packages/com.ufcorp.ufeel/Runtime/API.md) | [Survivor](../Mixed/Survivor/README.md)

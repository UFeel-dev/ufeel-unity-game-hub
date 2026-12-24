# Hush

> [<- Scene Reference](../../GameHub/Scenes.md)

## Role

First-person horror demo driven by the player's heart rate, stress and face. The monster hears the player's real heartbeat.

## Demo flow

1. Prologue by a candle. A 60 s breathing guide captures the resting heart rate and the resting face. The atmosphere stays steady during calibration.
2. Find 3 fuses. The first one wakes the monster. Lights, music, heartbeat and vignette follow the player.
3. The monster roams, then investigates what it hears. Its hearing range grows with the heart rate, and a startle within 10 m draws it. Seen, it chases.
4. Hide in a wardrobe and meditate for real, eyes closed counts double. A rising heart or a startle gives the player away, a calm heart sends the monster away.
5. Restore the power at the fuse box and leave through the front door. The end screen shows the heart timeline with each event and how many times the player was startled.

## Monster

`HushFigure` describes a jointed, hooded figure from primitives: a black void under the hood with two faint eyes, a ragged cape to the floor and long curled fingers. `HushFigureAnimator` poses it each frame. It glides with no foot contact, keeps its arms still while roaming, pauses at random, slowly turns its head to watch the player and snaps it now and then, and lunges with both arms in a chase. A breathing loop grows louder as it closes in, and a dread drone ducks the music when it is near.

The hub's interact key takes fuses, hides, leaves a wardrobe and uses the fuse box and door. Being caught sends the player back to the start.

## Signals

| Signal | Source | Use |
| --- | --- | --- |
| Heart rate | Watch, relative to the prologue baseline | Arousal backbone. Readings are held for 8 s, since the watch app can send every 5 s. |
| Stress | `UFeelAPI.HeartRate.Stress` | 35% of the heart arousal. Only in Bluetooth broadcast mode, not with the ufeel-watch Wi-Fi app. |
| Face | Valence and arousal, relative to the resting face of the prologue | A sudden rise in arousal acts at once, before the heart rate follows. A steady one counts for 30% beside the heart rate. It never lowers the heart arousal. Ignored in a dark camera frame. Without valence and arousal, the emotion probabilities replace them. |
| Eyes closed | Blink detection | Meditation bonus |

## Affect model

Arousal (0..1) and valence (-1..1) give a mood: Calm, Bored (calm for 40 s), Uneasy, Afraid, Panicked, or Amused (agitated and smiling). Arousal rises in about 1 s, faster on a startle, and falls in about 8 s.

Arousal sets how strong the lights, music and heartbeat react. A negative valence turns the house colder and paler and brings in the strings, even when the player is calm. A smile is taken out of the fear, so a laugh is neither a startle nor a successful scare.

The director runs a Build (75 s), Peak (25 s) and Relief (30 s) cycle. It asks for a scare when the player is below the target tension or bored. Panic held for 8 s forces Relief. The scare selector measures the fear rise after each scare and favours what works on this player.

## Code

| Path | Role |
| --- | --- |
| `Assets/Shared/Horror/` | Engine-free logic, tested in `tests/GameHub.Shared.Tests`: signals (`LiveAffectSource` over `HubServices.UFeel`), affect model, director, scare selector, meditation, monster brain and figure, atmosphere mapping, timeline, report, synths and `HorrorSession`. `HushLevel` lays out the house, `HushGame` holds the rules, `HushPlay` runs the game and the `Screens/` views. |
| `Assets/Games/Mixed/Horror/Scripts/Host/` | Unity side: `HorrorHost` (the `IHushStage` the game drives), `HushHouse` (builds the level from `Materials/`), `AtmosphereRig` (lights, fog, `Settings/HorrorGrading` saturation, vignette, heartbeat, music stems), `MonsterBody` (runtime NavMesh, breathing), `FigureRig` (builds and poses the monster), `HushSounds`. `HushSpace` converts positions, since the shared level uses Godot axes. |

**Tools > Horror > Bake Sounds** bakes the cues and music stems (`HorrorSynth`) into `Resources/HorrorAudio`.

The Godot hub plays the same game from `Games/Mixed/Horror`.

## Debug

Debug builds only, or with `--horror-debug` in a release build:

- **F9** shows the player signals, affect, startles, director, monster and scare meters, the arousal/valence plane and the measured effect of each scare.
- **F8** pauses the game and opens the debug options: debug keys, Unseen (the monster never notices or catches the player), freeze the monster, live or simulated signals, simulated mood, eyes, heart and face, next step, forced scares and the key bindings.

The debug keys are off by default, so a player cannot trigger them by accident. Every key goes through the hub's key bindings, in the Hush tab:

| Default key | Action |
| --- | --- |
| F8 | Debug options (always on) |
| M | Next simulated mood |
| B | Simulated startle |
| J | Next step |
| K | Freeze the monster |
| U / I / O / P | Force a noise, lights out, apparition or chase scare |

`--horror-sim` starts on simulated signals.

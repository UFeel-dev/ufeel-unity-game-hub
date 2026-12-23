# Survivor

> [<- Scene Reference](../../GameHub/Scenes.md)

![Survivor](../../Assets/survivor.png)

## Role

2D top-down survival game. Spells are cast by saying their name.

## Gameplay

- Pick a stage in the start menu and survive its waves.
- Move with the eyes, the keys, or toward the mouse.
- The eyes steer in 8 directions. Only looking right at the player stands still.
- Each stage ends with a boss. Beating it unlocks the next stage. The Rift is endless, with a boss every 5 minutes.
- Level-up: say a card's name, then the choose word. With French speech only the spell cards have a spoken name, so point at the others.
- Two paired spells at level 5 unlock their evolution, cast by saying both names.
- Elites have a colored ring and drop a chest of spell levels.
- Waves last 45 s. From wave 2, each break brings an event in turn: magnet, treasure orb, double XP.
- Runs earn essence for permanent upgrades in the start menu.
- The results screen shows each spell's damage and each enemy's kills.
- The Bestiary in the start menu lists the enemies, elites and bosses met, with their stats and counter.
- The Spellbook in the start menu lists the spells and evolutions by role. Each spell cast once shows a live preview of it in use, its phrase, effects, damage, cooldown, range, casts and kills.

Balance: [Survivor Balance Model](Balance.md).

## Voice

- One utterance gives at most one action.
- A spell is cast only when its whole name is heard. Talk, single words and locked spells do nothing.
- A spell said up to 0.35 s before it is ready waits for it.
- The thresholds are in `Assets/Shared/Survivor/Data/SurvivorVoiceDefaults.cs` and can be tuned live in the debug Voice tab.

## Keyboard Shortcuts

| Key | Action |
| --- | --- |
| **WASD** / **ZQSD** / arrows | Move |
| **Tab** | Move toward the mouse instead of the gaze |
| **C** | Voice input on or off |
| **R** | Redraw the level-up cards (Shuffle upgrade) |
| **Esc** | Pause |
| **F9** | Debug menu |

Keys can be rebound in **Pause > Settings > Controls > Key bindings**.

## Code

The game is engine-free code in `Assets/Shared/Survivor` (see [Shared code](../../../ARCHITECTURE.md#shared-code)), also run by the Godot hub.

| Script | Role |
| --- | --- |
| `SurvivorWorld` | Entities, fixed-order tick, timers and drawing |
| `SurvivorGameManager` | Run state, menus, rewards, debug and test modes, one partial file each |
| `SurvivorPlayerController` | Movement and aim |
| `SurvivorSpawnDirector` | Waves, elites and bosses |
| `SurvivorSpellController` | Spells, levels and evolutions |
| `SurvivorSpeechCommandAdapter` | Utterances to spell casts and card picks |
| `SurvivorSounds` | Cue playback, voice limits and mixing |
| `SurvivorMeshCanvas` | Draws everything as one premultiplied triangle list per run, with text in between |
| `SurvivorUi` | Screens and HUD, built on the `IUiLayer` widgets |

`Assets/Games/Mixed/Survivor/Scripts/Host` is the Unity side:

| Script | Role |
| --- | --- |
| `SurvivorHost` | Scene component. Ticks the world, follows the player and draws the world |
| `UnitySurvivorCanvas`, `SurvivorMeshGraphic` | `SurvivorMeshCanvas` as UI meshes with the `SurvivorPremultiplied` shader, and TextMesh Pro labels |
| `UnitySurvivorAudio` | Cue sources, music stems and the music low-pass |
| `UnitySurvivorUiBackend`, `UnitySurvivorDrawing` | UI layers and drawing nodes for the screens |
| `UnitySurvivorInput` | Mouse and screen-to-world conversions |

Translucent shapes look lighter than in the Godot hub, since Unity blends in linear color space. Unity has no compressor or limiter on the Survivor sounds.

## Debug Menu

**F9** during a run or in the start menus, in the editor and development builds, or with `--survivor-debug`. **Tab** switches tab, **Left** and **Right** change a value, **Shift** steps by 10.

| Tab | Content |
| --- | --- |
| Run | God mode, speed, time skips, boss warning, arena theme, end of the run |
| Player | Level, health, combo, stats, gaze grid |
| Spells | Spell levels, evolutions, cooldowns |
| Enemies | Spawns, elites, patterns, bosses, stage scaling |
| Events | Wave events, pickups |
| Progress | Stage, essence, cleared stages, bestiary, spellbook, meta progress, records |
| Perf | Perf overlay, auto-cast, enemy cap, stress spawns |
| Voice | Utterance overlay, voice thresholds |
| Audio | Music muffle, song and layers, every sound cue |

Before a run, only Progress, Voice and Audio are shown.

## Command Line

Arguments are passed to the player, for example `./UFeelGameHub.x86_64 --survivor-debug`. They apply when the Survivor door is entered.

| Argument | Effect |
| --- | --- |
| `--survivor-debug` | Debug menu in release builds |
| `--survivor-stage=<id>` | Stage: `verdant_grove`, `ember_wastes`, `hollow_crypt` or `rift` |
| `--survivor-benchmark[=<seconds>]` | 400 enemies with every spell, boss and evolution. Prints frame times and per-spell stats |
| `--survivor-sim` | A bot plays a fresh run, casting every 1.3 s, and prints its progress |
| `--survivor-preview=<screen>[:<index>]` | Opens one screen, saving nothing |

Preview screens: `menu`, `stages`, `shop`, `settings`, `stats`, `upgrade`, `results`, `bestiary:<page>`, `spellbook:<page>`, `debug:<tab>`, `menu-debug:<tab>`, `pause`, `hud`, `boss:<index>`.

## Adding Content

The catalogs in `Assets/Shared/Survivor/Data` hold every stage, enemy, spell, evolution, status, upgrade, cue and arena theme. Run `dotnet test tests/GameHub.Shared.Tests` after a change. The Godot hub copies them with its `tools/update-shared.sh`.

### Stages

- A `SurvivorStageDefinition` in `SurvivorStages`, with its wave segments, scripted spawns, health and damage growth, boss, theme and music.

### Enemies

- A class deriving from `SurvivorEnemyBase` (`SurvivorBossBase` for a boss) in `Assets/Shared/Survivor/Enemies/<Name>`, and a `SurvivorEnemyDefinition` in `SurvivorEnemies`, in `Summoned` when only another enemy spawns it.
- Its shape and particles go in `SurvivorScenes`.
- Its id, ability and counter fill the Bestiary.
- Attacks use the telegraph, projectile and hazard fields, and warn at least 0.5 s ahead.

### Spells

- A `SurvivorSpellDefinition` in `SurvivorSpells`, with English, French and German phrases and an English and French description for the Spellbook.
- `Effect` picks the behavior: projectile, strike, zone, scatter, dash, teleport, grapple, shield, haste, decoy, slow time or echo.
- `SurvivorHit` sets damage, knockback, shake, statuses and hit effects. Statuses are in `SurvivorStatuses`.
- A spell with `StartsUnlocked` off needs an upgrade with a `SurvivorUnlockSpellUpgradeEffect` in `SurvivorUpgrades`.
- Levels 2 to 5 are generated for every spell.
- `SurvivorEvolutions` pairs two spells with their evolution.
- Its visuals go in `SurvivorScenes`.

### Sounds

- **Tools > Survivor > Bake Sounds** bakes the cues (`SurvivorSynth`) and music stems (`SurvivorMusicSynth`) into `Resources/SurvivorAudio`.
- Each song has a base, pulse and boss stem, named after the stage's `Music` field. The menus play `Assets/Common/Resources/Music/Survivor.wav`.
- `SurvivorCues` sets the volume, pitch, voice cap and priority of each cue.

## Folders

| Folder | Content |
| --- | --- |
| `Assets/Shared/Survivor/Data` | Catalogs |
| `Assets/Shared/Survivor/World`, `Core` | World, entities, collisions, math |
| `Assets/Shared/Survivor/Game` | Game manager, arena, meta progress, records, Spellbook preview |
| `Assets/Shared/Survivor/Player`, `Spells`, `Enemies`, `Combat`, `Stages`, `Upgrades` | Gameplay |
| `Assets/Shared/Survivor/Input` | Voice commands and tuning |
| `Assets/Shared/Survivor/Audio`, `Synth` | Cues, mixer, music, synths |
| `Assets/Shared/Survivor/Visuals` | Canvas, particles, glows, boss looks |
| `Assets/Shared/Survivor/Screens`, `UI` | HUD and screens |
| `Assets/Games/Mixed/Survivor/Scripts/Host` | Unity host |
| `Assets/Games/Mixed/Survivor/Resources` | Baked cues and music stems, mesh shader |
| `Assets/Games/Mixed/Survivor/Editor` | Sound baker |

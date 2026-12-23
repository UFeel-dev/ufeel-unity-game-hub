using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public sealed partial class SurvivorGameManager
    {
        private const string DebugArgument = "--survivor-debug";
        private const float VictoryTestLead = 10f;
        private const float SkipSeconds = 30f;
        private const int LethalDamage = 100000;
        private const float PatternDistance = 520f;
        private const int EssenceStep = 100;
        private const int StressStep = 50;
        private const int MaximumSpawnCount = 500;
        private const int MaximumStressCount = 3000;

        private static readonly float[] DebugSpeeds = { 0.1f, 0.25f, 0.5f, 1f, 2f, 4f, 8f };
        private static readonly (string Name, SurvivorArenaTheme Theme)[] Themes =
        {
            ("Grove", SurvivorThemes.Grove),
            ("Ember", SurvivorThemes.Ember),
            ("Crypt", SurvivorThemes.Crypt),
            ("Rift", SurvivorThemes.Rift),
        };

        private bool debugGodMode;
        private bool debugGazeGrid;
        private bool debugLevelsFrozen;
        private float debugSpeed = 1f;
        private int spawnCount = 10;
        private int stressCount = 300;
        private SurvivorSpawnPattern debugPattern;
        private SurvivorEliteModifier debugElite;
        private int debugTheme;
        private int debugTab;
        private int debugRow;
        private int menuDebugTab;
        private int menuDebugRow;
        private bool debugMuffle = true;

        private bool IsDebugAvailable => launch.IsDebugBuild || launch.Has(DebugArgument);

        private static string Count(int value) => value.ToString(CultureInfo.InvariantCulture);

        private static T Cycle<T>(T current, int step)
            where T : struct, Enum
        {
            T[] values = (T[])Enum.GetValues(typeof(T));
            int index = Array.IndexOf(values, current);
            return values[(((index + Math.Sign(step)) % values.Length) + values.Length) % values.Length];
        }

        private static float StatStep(SurvivorStat stat)
        {
            return stat switch
            {
                SurvivorStat.Piercing => 1f,
                SurvivorStat.Damage => 0.25f,
                SurvivorStat.CriticalChance or SurvivorStat.CooldownReduction => 0.05f,
                _ => 0.1f,
            };
        }

        private static string SoundName(SurvivorSound sound)
        {
            string name = sound.ToString();
            System.Text.StringBuilder words = new();
            for (int i = 0; i < name.Length; i++)
            {
                if (i > 0 && char.IsUpper(name[i]))
                    words.Append(' ');

                words.Append(i > 0 && char.IsUpper(name[i]) ? char.ToLowerInvariant(name[i]) : name[i]);
            }

            return words.ToString();
        }

        private static string SoundGroup(SurvivorSound sound)
        {
            string name = sound.ToString();
            return name switch
            {
                _ when name.StartsWith("Cast", StringComparison.Ordinal) || name is "ShieldBreak" or "Drain" => "Casts",
                _ when name.StartsWith("Impact", StringComparison.Ordinal) || name.StartsWith("Meteor", StringComparison.Ordinal) || name == "Zap" => "Impacts",
                _ when name.StartsWith("Boss", StringComparison.Ordinal) => "Bosses",
                _ when name.StartsWith("Enemy", StringComparison.Ordinal) || name is "Telegraph" or "Explosion" or "Summon" or "ShieldBlock" or "Blink" or "Lob" => "Enemies",
                _ when name.StartsWith("Player", StringComparison.Ordinal) || name is "Heartbeat" or "Denied" => "Player",
                _ when name.Contains("Pickup", StringComparison.Ordinal) || name == "ChestOpen" => "Pickups",
                _ => "Progress",
            };
        }

        private bool TryOpenDebugMenu()
        {
            if (!IsDebugAvailable || !UiFocus.IsFree || !HubServices.Keys.Down(MenuKey.Debug))
                return false;

            OpenDebugMenu();
            return true;
        }

        private void OpenDebugMenu()
        {
            if (!IsRunInProgress)
            {
                OpenMenuDebug();
                return;
            }

            state = SurvivorGameState.Paused;
            hud!.SetTarget(null);
            ISurvivorDebugScreen menu = ui.Debug(DebugCategories(), debugTab, debugRow);
            OpenScreen(menu, _ =>
            {
                debugTab = menu.Tab;
                debugRow = menu.Row;
                Action? pending = menu.Pending;
                CloseScreen();
                state = SurvivorGameState.Playing;
                pending?.Invoke();
            });
        }

        private List<SurvivorDebugCategory> DebugCategories()
        {
            return new List<SurvivorDebugCategory>
            {
                new("Run", RunRows()),
                new("Player", PlayerRows()),
                new("Spells", SpellRows()),
                new("Enemies", EnemyRows()),
                new("Events", EventRows()),
                new("Progress", ProgressRows()),
                new("Perf", PerfRows()),
                new("Voice", VoiceRows()),
                AudioCategory(),
            };
        }

        private void OpenMenuDebug()
        {
            Action reopen = reopenScreen ?? OpenMainMenu;
            ISurvivorDebugScreen menu = ui.Debug(MenuDebugCategories(), menuDebugTab, menuDebugRow);
            OpenScreen(menu, _ =>
            {
                menuDebugTab = menu.Tab;
                menuDebugRow = menu.Row;
                CloseScreen();
                reopen();
            });
        }

        private List<SurvivorDebugCategory> MenuDebugCategories()
        {
            return new List<SurvivorDebugCategory>
            {
                new("Progress", ProgressRows()),
                new("Voice", VoiceRows()),
                AudioCategory(),
            };
        }

        private List<SurvivorDebugRow> RunRows()
        {
            float lastSeconds = stage.DurationSeconds - VictoryTestLead;
            return new List<SurvivorDebugRow>
            {
                SurvivorDebugRow.Resume("Resume the run", () => { }, "Resume"),
                SurvivorDebugRow.Toggle("God mode", () => debugGodMode, value => debugGodMode = value),
                SurvivorDebugRow.Stepper("Game speed", () => FormattableString.Invariant($"x{debugSpeed}"), step =>
                {
                    int index = Math.Clamp(Array.IndexOf(DebugSpeeds, debugSpeed) + Math.Sign(step), 0, DebugSpeeds.Length - 1);
                    debugSpeed = DebugSpeeds[index];
                    return FormattableString.Invariant($"Game speed x{debugSpeed}");
                }),
                SurvivorDebugRow.Actions(
                    "Time",
                    () => $"{CurrentTime()} - wave {SurvivorWaves.Number(score.SurvivalTime)}",
                    new SurvivorDebugButton($"+{SkipSeconds:0} s", () => Skip(SkipSeconds)),
                    new SurvivorDebugButton("Next wave", SkipToNextWave),
                    new SurvivorDebugButton(
                        "Boss warning",
                        () => Skip(stage.BossTime(bossIndex) - BossWarningSeconds - 2f - score.SurvivalTime),
                        IsEnabled: () => stage.BossAt(bossIndex) != null && !IsBossFight && score.SurvivalTime < stage.BossTime(bossIndex) - BossWarningSeconds - 2f),
                    new SurvivorDebugButton(
                        SurvivorLocalization.Time((int)lastSeconds),
                        () => Skip(lastSeconds - score.SurvivalTime),
                        IsEnabled: () => !stage.Endless && score.SurvivalTime < lastSeconds)),
                SurvivorDebugRow.Stepper("Arena theme", () => Themes[debugTheme].Name, step =>
                {
                    debugTheme = (debugTheme + Math.Sign(step) + Themes.Length) % Themes.Length;
                    arena.Theme = Themes[debugTheme].Theme;
                    return $"Arena theme {Themes[debugTheme].Name}";
                }),
                SurvivorDebugRow.Actions(
                    "End the run",
                    null,
                    new SurvivorDebugButton("Win", Resume: () => EndRun(victory: true)),
                    new SurvivorDebugButton("Lose", Resume: () => EndRun(victory: false))),
            };
        }

        private List<SurvivorDebugRow> ProgressRows()
        {
            return new List<SurvivorDebugRow>
            {
                SurvivorDebugRow.Stepper("Stage", () => stage.DisplayName, step =>
                {
                    int count = SurvivorStages.All.Count;
                    SelectStage(SurvivorStages.All[(IndexOf(SurvivorStages.All, stage) + Math.Sign(step) + count) % count]);
                    return $"Stage {stage.DisplayName}";
                }),
                SurvivorDebugRow.Stepper("Essence", () => Count(SurvivorMetaProgress.Essence), step =>
                {
                    SurvivorMetaProgress.AddEssence(step * EssenceStep);
                    return $"Essence {SurvivorMetaProgress.Essence}";
                }),
                SurvivorDebugRow.Actions(
                    "Stages",
                    () => $"{SurvivorStages.All.Count(candidate => SurvivorMetaProgress.IsCleared(candidate.Id))} cleared",
                    new SurvivorDebugButton("Clear all", () =>
                    {
                        foreach (SurvivorStageDefinition cleared in SurvivorStages.All)
                            SurvivorMetaProgress.MarkCleared(cleared.Id);

                        return "Every stage unlocked";
                    })),
                SurvivorDebugRow.Actions("Bestiary", BestiaryProgress, new SurvivorDebugButton("Meet all", MeetAll)),
                SurvivorDebugRow.Actions("Spellbook", SpellbookProgress, new SurvivorDebugButton("Learn all", LearnAllSpells)),
                SurvivorDebugRow.Actions("Meta progress", null, new SurvivorDebugButton("Reset", ResetMeta)),
                SurvivorDebugRow.Command("Best records", ResetRecords, () => $"{SurvivorRecords.BestScore} - {SurvivorLocalization.Time(SurvivorRecords.BestSeconds)}", "Reset"),
            };
        }

        private List<SurvivorDebugRow> PlayerRows()
        {
            List<SurvivorDebugRow> rows = new()
            {
                SurvivorDebugRow.Stepper("Level", () => Count(progression.Level), step =>
                {
                    progression.SetLevel(progression.Level + step);
                    return $"Level {progression.Level}";
                }),
                SurvivorDebugRow.Toggle("Gain levels", () => !debugLevelsFrozen, value => debugLevelsFrozen = !value),
                SurvivorDebugRow.Resume("Level up", () => GainExperience(progression.ExperienceToNextLevel - progression.Experience)),
                SurvivorDebugRow.Toggle("Gaze grid", () => debugGazeGrid, value => debugGazeGrid = value),
                SurvivorDebugRow.Stepper("Health", () => $"{playerHealth.CurrentHealth} / {playerHealth.MaxHealth}", step =>
                {
                    if (step > 0)
                        playerHealth.Heal(step);
                    else if (playerHealth.CurrentHealth > 1)
                        playerHealth.TakeDamage(Math.Min(-step, playerHealth.CurrentHealth - 1));

                    return $"Health {playerHealth.CurrentHealth} / {playerHealth.MaxHealth}";
                }),
                SurvivorDebugRow.Stepper("Max health", () => Count(playerHealth.MaxHealth), step =>
                {
                    if (step > 0)
                        playerHealth.IncreaseMaxHealth(step);

                    return step > 0 ? $"Max health {playerHealth.MaxHealth}" : "Max health only goes up";
                }),
                SurvivorDebugRow.Stepper("Combo", () => Count(combo.Count), step =>
                {
                    if (step < 0)
                        combo.Reset();

                    for (int i = 0; i < step; i++)
                        AddComboKill();

                    return $"Combo {combo.Count}";
                }),
                SurvivorDebugRow.Actions(
                    "All stats",
                    null,
                    new SurvivorDebugButton("Max", () =>
                    {
                        Stats.Maximize();
                        return "Stats at their caps";
                    }),
                    new SurvivorDebugButton("Reset", () =>
                    {
                        Stats.Reset();
                        return "Stats reset";
                    })),
            };

            foreach (SurvivorStat stat in SurvivorRunStats.Stats)
            {
                float cap = SurvivorRunStats.Cap(stat);
                rows.Add(SurvivorDebugRow.Stepper(
                    SurvivorLocalization.StatName(stat),
                    () => SurvivorLocalization.StatValue(stat, Stats.Bonus(stat)),
                    step =>
                    {
                        Stats.Add(stat, step * StatStep(stat));
                        return $"{SurvivorLocalization.StatName(stat)} {SurvivorLocalization.StatValue(stat, Stats.Bonus(stat))}";
                    },
                    () => float.IsFinite(cap) ? $"cap {SurvivorLocalization.StatValue(stat, cap)}" : "no cap"));
            }

            return rows;
        }

        private List<SurvivorDebugRow> SpellRows()
        {
            List<SurvivorDebugRow> rows = new()
            {
                SurvivorDebugRow.Actions(
                    "All spells",
                    null,
                    new SurvivorDebugButton("Unlock", () =>
                    {
                        spellController.UnlockAllSpells();
                        return "All spells unlocked";
                    }),
                    new SurvivorDebugButton("Max level", () =>
                    {
                        spellController.MaximizeSpellLevels();
                        return "Unlocked spells at max level";
                    }),
                    new SurvivorDebugButton("Evolutions", () =>
                    {
                        spellController.UnlockAllEvolutions();
                        return "Evolutions unlocked";
                    }),
                    new SurvivorDebugButton("Cooldowns", () =>
                    {
                        spellController.ResetCooldowns();
                        return "Cooldowns reset";
                    })),
            };

            foreach (SurvivorSpellDefinition spell in spellController.SpellDefinitions)
            {
                bool evolution = spellController.IsEvolution(spell.Id);
                rows.Add(SurvivorDebugRow.Stepper(
                    spellController.HudName(spell),
                    () => SpellLevelText(spell.Id),
                    step =>
                    {
                        spellController.SetSpellLevel(spell.Id, spellController.SpellLevel(spell.Id) + Math.Sign(step));
                        return $"{spell.DisplayName} {SpellLevelText(spell.Id)}";
                    },
                    () => evolution ? "Evolution" : spell.Role.ToString()));
            }

            return rows;
        }

        private List<SurvivorDebugRow> EnemyRows()
        {
            List<SurvivorDebugRow> rows = new()
            {
                SurvivorDebugRow.Toggle("Enemy spawns", () => spawnDirector.SpawningEnabled, value => spawnDirector.SpawningEnabled = value),
                SurvivorDebugRow.Resume("Kill all enemies", KillAllEnemies),
                SurvivorDebugRow.Stepper("Spawn count", () => Count(spawnCount), step =>
                {
                    spawnCount = Math.Clamp(spawnCount + step, 1, MaximumSpawnCount);
                    return $"Spawns {spawnCount} at a time";
                }),
                SurvivorDebugRow.Stepper("Elite modifier", () => debugElite.ToString(), step =>
                {
                    debugElite = Cycle(debugElite, step);
                    return $"Elites spawn {debugElite}";
                }),
                SurvivorDebugRow.Stepper("Spawn pattern", () => debugPattern.ToString(), step =>
                {
                    debugPattern = Cycle(debugPattern, step);
                    return $"Patterns spawn as a {debugPattern}";
                }),
                SurvivorDebugRow.Actions("Boss", () => IsBossFight ? BossName(boss!) : "-", BossButtons()),
                SurvivorDebugRow.Info("Stage scaling", () =>
                {
                    SurvivorEnemyScaling scaling = stage.ScalingAt(score.SurvivalTime);
                    return FormattableString.Invariant($"health x{scaling.Health:0.00} - damage x{scaling.Damage:0.00}");
                }),
            };

            foreach (SurvivorEnemyDefinition enemy in spawnDirector.EnemyTypes)
            {
                string name = enemy.DisplayName;
                rows.Add(SurvivorDebugRow.Actions(
                    name,
                    () => enemy.Tier.ToString(),
                    new SurvivorDebugButton("Spawn", () =>
                    {
                        spawnDirector.SpawnNow(enemy, spawnCount);
                        return $"Spawned {spawnCount} {name}";
                    }),
                    new SurvivorDebugButton("Elite", () =>
                    {
                        spawnDirector.SpawnElite(enemy, debugElite);
                        return $"Spawned a {debugElite} {name}";
                    }),
                    new SurvivorDebugButton("Pattern", () =>
                    {
                        spawnDirector.SpawnPattern(enemy, spawnCount, debugPattern, PatternDistance);
                        return $"Spawned a {debugPattern} of {spawnCount} {name}";
                    })));
            }

            return rows;
        }

        private SurvivorDebugButton[] BossButtons()
        {
            List<SurvivorDebugButton> buttons = new();
            HashSet<SurvivorEnemyDefinition> seen = new();
            foreach (SurvivorStageDefinition candidate in SurvivorStages.All)
            {
                if (candidate.Boss is not SurvivorEnemyDefinition definition || !seen.Add(definition))
                    continue;

                buttons.Add(new SurvivorDebugButton(
                    definition.DisplayName,
                    Resume: () =>
                    {
                        bossWarned = true;
                        SpawnBoss(definition);
                    },
                    IsEnabled: () => !IsBossFight));
            }

            return buttons.ToArray();
        }

        private List<SurvivorDebugRow> EventRows()
        {
            return new List<SurvivorDebugRow>
            {
                SurvivorDebugRow.Actions(
                    "Wave event",
                    null,
                    new SurvivorDebugButton("Magnet", Resume: () => TriggerWaveEvent(SurvivorWaveEvent.Magnet)),
                    new SurvivorDebugButton("Treasure", Resume: () => TriggerWaveEvent(SurvivorWaveEvent.Treasure)),
                    new SurvivorDebugButton("Double XP", Resume: () => TriggerWaveEvent(SurvivorWaveEvent.DoubleExperience))),
                SurvivorDebugRow.Actions(
                    "Drop a pickup",
                    null,
                    ((SurvivorPickupKind[])Enum.GetValues(typeof(SurvivorPickupKind))).Select((kind, index) => new SurvivorDebugButton(
                        kind.ToString(),
                        () => Drop(kind, SurvivorMath.FromAngle((index * SurvivorMath.Tau / 4f) - (SurvivorMath.Pi / 2f)) * 140f))).ToArray()),
            };
        }

        private List<SurvivorDebugRow> PerfRows()
        {
            return new List<SurvivorDebugRow>
            {
                SurvivorDebugRow.Toggle("Perf overlay", () => perfOverlay!.Visible, value => perfOverlay!.Visible = value),
                SurvivorDebugRow.Toggle("Auto-cast spells", () => spellController.AutoCast, value => spellController.AutoCast = value),
                SurvivorDebugRow.Toggle(
                    "Uncapped enemies",
                    () => spawnDirector.EnemyLimitOverride != null,
                    value => spawnDirector.EnemyLimitOverride = value ? int.MaxValue : null),
                SurvivorDebugRow.Stepper("Stress count", () => Count(stressCount), step =>
                {
                    stressCount = Math.Clamp(stressCount + (step * StressStep), StressStep, MaximumStressCount);
                    return $"Stress spawns {stressCount} enemies";
                }),
                SurvivorDebugRow.Actions("Stress spawn", () => $"{World.Enemies.Count} alive", new SurvivorDebugButton("Spawn", StressSpawn)),
            };
        }

        private SurvivorDebugCategory AudioCategory()
        {
            IReadOnlyList<SurvivorSound> sounds = SurvivorSounds.AllSounds;
            List<SurvivorSound> ordered = new();
            List<ChipSection> sections = new();
            foreach (IGrouping<string, SurvivorSound> group in sounds.GroupBy(SoundGroup))
            {
                ordered.AddRange(group);
                sections.Add(new ChipSection(group.Key, group.Select(SoundName).ToArray()));
            }

            List<SurvivorDebugRow> rows = new()
            {
                SurvivorDebugRow.Toggle("Muffle music", () => debugMuffle, value => debugMuffle = value),
                SurvivorDebugRow.Stepper("Song", () => music.Song.Length == 0 ? stage.Music : music.Song, step =>
                {
                    string[] songs = SurvivorStages.All.Select(entry => entry.Music).Distinct().ToArray();
                    int current = Array.IndexOf(songs, music.Song.Length == 0 ? stage.Music : music.Song);
                    string next = songs[(current + Math.Sign(step) + songs.Length) % songs.Length];
                    music.Play(next);
                    return $"Playing the {next} song";
                }),
                SurvivorDebugRow.Toggle("Layered music", () => music.Layered, value =>
                {
                    if (value)
                        music.Play(music.Song.Length == 0 ? stage.Music : music.Song);
                    else
                        music.Layered = false;
                }),
                SurvivorDebugRow.Toggle("Boss music layer", () => music.BossActive, value => music.BossActive = value),
            };
            return new SurvivorDebugCategory("Audio", rows, sections, index =>
            {
                World.Sounds.PlayAt(ordered[index], player.Position);
                return $"Playing {SoundName(ordered[index])}";
            });
        }

        private List<SurvivorDebugRow> VoiceRows()
        {
            SurvivorSpeechCommandAdapter voice = spellController.Voice;
            SurvivorVoiceTuning tuning = voice.Tuning;
            return new List<SurvivorDebugRow>
            {
                SurvivorDebugRow.Toggle("Voice overlay", () => voiceOverlay!.Visible, value => voiceOverlay!.Visible = value),
                Tune("Min word confidence", () => tuning.MinWordConfidence, value => tuning.MinWordConfidence = value, 0.05f, 1f),
                Tune("Min mean confidence", () => tuning.MinMeanConfidence, value => tuning.MinMeanConfidence = value, 0.05f, 1f),
                Tune("Max extra words", () => tuning.MaxExtraWords, value => tuning.MaxExtraWords = (int)value, 1f, 5f),
                Tune("Min peak level", () => tuning.MinPeakLevel, value => tuning.MinPeakLevel = value, 0.005f, 0.5f),
                Tune("Stable partials", () => tuning.StablePartials, value => tuning.StablePartials = (int)value, 1f, 6f),
                Tune("Combo grace (s)", () => tuning.ComboGraceSeconds, value => tuning.ComboGraceSeconds = value, 0.1f, 2f),
                Tune("End silence (s)", () => tuning.EndSilenceSeconds, value => tuning.EndSilenceSeconds = value, 0.05f, 1.5f, 0.2f),
                Tune("Cast buffer (s)", () => tuning.CastBufferSeconds, value => tuning.CastBufferSeconds = value, 0.05f, 1f),
                SurvivorDebugRow.Actions("Voice tuning", null, new SurvivorDebugButton("Reset", () =>
                {
                    voice.ResetTuning();
                    return "Voice tuning reset";
                })),
            };
        }

        private SurvivorDebugRow Tune(string label, Func<float> get, Action<float> set, float step, float maximum, float minimum = 0f)
        {
            string Text() => get().ToString("0.###", CultureInfo.InvariantCulture);
            return SurvivorDebugRow.Stepper(label, Text, direction =>
            {
                set(Math.Clamp(MathF.Round((get() / step) + direction) * step, minimum, maximum));
                spellController.Voice.ApplyTuning();
                return $"{label} {Text()}";
            });
        }

        private static string ResetMeta()
        {
            SurvivorMetaProgress.Reset();
            return "Essence, upgrades, cleared stages, bestiary and spellbook reset";
        }

        private string MeetAll()
        {
            Dictionary<string, int> met = BestiaryEnemies().Select(enemy => enemy.Id).Concat(EliteModifiers.Select(EliteId)).ToDictionary(id => id, _ => 0);
            SurvivorMetaProgress.RecordEncounters(met);
            return "Every enemy met";
        }

        private string StressSpawn()
        {
            spawnDirector.SpawnMixed(stressCount);
            return $"Spawned {stressCount} enemies";
        }

        private static string ResetRecords()
        {
            SurvivorRecords.Reset();
            return "Best records reset";
        }

        private string CurrentTime()
        {
            return SurvivorLocalization.Time((int)score.SurvivalTime);
        }

        private string Skip(float seconds)
        {
            score.Skip(Math.Max(0.1f, seconds));
            return $"Time {CurrentTime()}";
        }

        private string SkipToNextWave()
        {
            float next = (SurvivorWaves.Number(score.SurvivalTime) * SurvivorWaves.CycleSeconds) + 0.01f;
            Skip(next - score.SurvivalTime);
            return $"Wave {SurvivorWaves.Number(score.SurvivalTime)}";
        }

        private void KillAllEnemies()
        {
            foreach (SurvivorEnemyBase enemy in World.Enemies.Enemies.Where(enemy => enemy.IsAlive).ToList())
                enemy.TakeDamage(LethalDamage);
        }

        private string Drop(SurvivorPickupKind kind, Vector2 offset)
        {
            SurvivorPickup.Spawn(World, player.Position + offset, kind);
            return $"Dropped a {kind.ToString().ToLowerInvariant()}";
        }

        private string SpellLevelText(string spellId)
        {
            int level = spellController.SpellLevel(spellId);
            if (spellController.IsEvolution(spellId))
                return level == 0 ? "Locked" : "Unlocked";

            return level == 0 ? "Locked" : $"Lv {level}/{SurvivorSpellController.MaximumSpellLevel}";
        }
    }
}

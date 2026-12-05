using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public sealed partial class SurvivorGameManager
    {
        private const float BenchmarkBossSeconds = 2f;
        private const string BenchmarkArgument = "--survivor-benchmark";
        private const int BenchmarkEnemies = 400;
        private const int BenchmarkSpawnsPerFrame = 20;
        private const float BenchmarkReportInterval = 5f;
        private const float DefaultBenchmarkSeconds = 60f;

        private readonly List<double> benchmarkFrames = new();
        private float benchmarkDuration;
        private float benchmarkElapsed;
        private float benchmarkReportTimer;
        private readonly System.Diagnostics.Stopwatch benchmarkClock = new();
        private double benchmarkLastMilliseconds;
        private int benchmarkBossPhase = -1;
        private ISurvivorOverlay? perfOverlay;
        private ISurvivorOverlay? voiceOverlay;

        private bool IsBenchmark => benchmarkDuration > 0f;

        private async void StartBenchmark(float seconds)
        {
            benchmarkDuration = seconds;
            benchmarkReportTimer = BenchmarkReportInterval;
            benchmarkClock.Restart();
            benchmarkLastMilliseconds = 0.0;
            perfOverlay!.Visible = true;
            BeginRunState();
            debugGodMode = true;
            await spellController.BeginRunAsync(listen: false);
            spellController.UnlockAllSpells();
            spellController.MaximizeSpellLevels();
            spellController.UnlockAllEvolutions();
            spellController.AutoCast = true;
            spawnDirector.EnemyLimitOverride = BenchmarkEnemies;
            HubServices.Log.Info(FormattableString.Invariant($"Survivor benchmark: {seconds:0} s, {BenchmarkEnemies} enemies, all spells at max level"));
        }

        private void TickBenchmark()
        {
            double now = benchmarkClock.Elapsed.TotalMilliseconds;
            double frameMilliseconds = now - benchmarkLastMilliseconds;
            benchmarkLastMilliseconds = now;
            if (state == SurvivorGameState.UpgradeSelection && currentUpgradeChoices.Count > 0)
                CompleteUpgrade(0);

            if (!IsPlaying)
                return;

            benchmarkFrames.Add(frameMilliseconds);
            float unscaledDelta = (float)(frameMilliseconds / 1000.0);
            benchmarkElapsed += unscaledDelta;
            benchmarkReportTimer -= unscaledDelta;

            if (bossIndex == 0 && stage.BossAt(0) is SurvivorEnemyDefinition benchmarkBoss && benchmarkElapsed >= BenchmarkBossSeconds)
            {
                bossWarned = true;
                bossIndex = 1;
                SpawnBoss(benchmarkBoss);
                HubServices.Log.Info(FormattableString.Invariant($"Survivor benchmark: boss {boss?.Definition?.DisplayName ?? "missing"} with {boss?.MaxHealth ?? 0} health"));
            }

            if (boss != null && IsBossFight && benchmarkReportTimer <= 0f)
                boss.TakeDamage(Math.Max(1, boss.MaxHealth / 4));

            if (boss != null && benchmarkBossPhase != (IsBossFight ? boss.Phase : -1))
            {
                benchmarkBossPhase = IsBossFight ? boss.Phase : -1;
                HubServices.Log.Info(FormattableString.Invariant($"Survivor benchmark: boss {(IsBossFight ? $"phase {boss.Phase + 1}" : "defeated")} at {benchmarkElapsed:0.0} s"));
            }

            int missing = BenchmarkEnemies - (World.Enemies.Count);
            if (missing > 0)
                spawnDirector.SpawnMixed(Math.Min(missing, BenchmarkSpawnsPerFrame));

            if (benchmarkReportTimer <= 0f)
            {
                benchmarkReportTimer = BenchmarkReportInterval;
                ReportBenchmark();
            }

            if (benchmarkElapsed >= benchmarkDuration)
            {
                foreach ((string spellId, SurvivorSpellStats.Entry spell) in SpellStats.ByDamage)
                    HubServices.Log.Info(FormattableString.Invariant($"  {spellId}: {spell.Damage} damage, {spell.Kills} kills, {spell.Casts} casts"));

                HubServices.Log.Info("Survivor benchmark done");
                HubServices.Flow.Quit();
            }
        }

        private void ReportBenchmark()
        {
            if (benchmarkFrames.Count == 0)
                return;

            List<double> sorted = benchmarkFrames.OrderBy(value => value).ToList();
            double average = sorted.Average();
            double p99 = sorted[Math.Min(sorted.Count - 1, (int)(sorted.Count * 0.99))];
            double worst = sorted[^1];
            HubServices.Log.Info(FormattableString.Invariant(
                $"[{benchmarkElapsed,5:0.0} s] enemies {World.Enemies.Count,3} | frame avg {average:0.00} ms p99 {p99:0.00} ms worst {worst:0.00} ms | entities {World.Entities.Count} | {launch.EngineStats()}"));
            benchmarkFrames.Clear();
        }
    }
}

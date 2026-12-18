using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public sealed partial class SurvivorGameManager
    {
        private const float MultiKillWindow = 0.3f;
        private const int MultiKillCount = 5;
        private const float SlowMotionDuration = 0.35f;
        private const float SlowMotionScale = 0.3f;
        private const float TreasureDistance = 260f;
        private const float DropChancePerExperience = 0.015f;
        private const float LevelUpRadius = 320f;
        private const float LevelUpRepulse = 900f;
        private const float BombRadius = 650f;
        private const int BombDamage = 20;

        private static readonly Rgba LevelUpColor = new(0.45f, 1f, 0.75f);
        private static readonly Rgba BombColor = new(1f, 0.6f, 0.2f);
        private static readonly Rgba HeartColor = new(1f, 0.35f, 0.42f);
        private static readonly Rgba MagnetColor = new(0.55f, 0.85f, 1f);
        private static readonly Rgba ChestColor = new(1f, 0.82f, 0.3f);

        private readonly SurvivorCombo combo = new();
        private readonly Queue<float> recentKillTimes = new();
        private readonly List<SurvivorEnemyBase> enemyQuery = new();
        private float slowMotionRemaining;
        private int eventWave;
        private SurvivorWaveEvent waveEvent;

        public void CollectPickup(SurvivorPickupKind kind, Vector2 position)
        {
            if (!IsPlaying)
                return;

            switch (kind)
            {
                case SurvivorPickupKind.Heart:
                    World.Sounds.Play(SurvivorSound.HeartPickup);
                    playerHealth.Heal(1);
                    Shout(SurvivorLocalization.Text("+1 HP", "+1 PV"), HeartColor);
                    break;
                case SurvivorPickupKind.Magnet:
                    World.Sounds.Play(SurvivorSound.MagnetPickup);
                    AttractAllOrbs();
                    Shout(SurvivorLocalization.WaveEventShout(SurvivorWaveEvent.Magnet), MagnetColor);
                    break;
                case SurvivorPickupKind.Chest:
                    World.Sounds.Play(SurvivorSound.ChestOpen);
                    Shout(SurvivorLocalization.Text("CHEST!", "COFFRE !"), ChestColor);
                    pendingChests++;
                    OpenNextUpgrade();
                    break;
                default:
                    Detonate(position);
                    break;
            }
        }

        private void ResetRewards()
        {
            combo.Reset();
            recentKillTimes.Clear();
            slowMotionRemaining = 0f;
            eventWave = 1;
            waveEvent = SurvivorWaveEvent.None;
        }

        private void RegisterKillRewards(Vector2 position, int experience)
        {
            AddComboKill();

            if (World.Random.Value() < DropChancePerExperience * experience)
                SurvivorPickup.Spawn(World, position, RollPickup());

            TrackMultiKill();
        }

        private void AddComboKill()
        {
            if (!combo.RegisterKill())
                return;

            hud!.ShowBanner(SurvivorLocalization.ComboMilestone(combo.Count), UiPalette.Warning);
            World.Sounds.Play(SurvivorSound.ComboMilestone, 1f, 1f + (combo.Count / 400f));
        }

        private SurvivorPickupKind RollPickup()
        {
            float roll = World.Random.Value();
            if (roll < 0.45f)
                return SurvivorPickupKind.Heart;

            return roll < 0.75f ? SurvivorPickupKind.Magnet : SurvivorPickupKind.Bomb;
        }

        private void TrackMultiKill()
        {
            float now = HubServices.Clock.UnscaledTime;
            recentKillTimes.Enqueue(now);
            while (recentKillTimes.Peek() < now - MultiKillWindow)
                recentKillTimes.Dequeue();

            if (recentKillTimes.Count < MultiKillCount)
                return;

            recentKillTimes.Clear();
            slowMotionRemaining = SlowMotionDuration;
            player.Shake(0.35f);
        }

        private void UpdateWaveEvent()
        {
            int wave = SurvivorWaves.Number(score.SurvivalTime);
            if (wave == eventWave)
                return;

            eventWave = wave;
            SurvivorWaveEvent next = SurvivorWaves.EventFor(wave);
            if (next == SurvivorWaveEvent.None)
                World.Sounds.Play(SurvivorSound.WaveHorn);

            TriggerWaveEvent(next);
        }

        private void TriggerWaveEvent(SurvivorWaveEvent next)
        {
            waveEvent = next;
            switch (waveEvent)
            {
                case SurvivorWaveEvent.None:
                    return;
                case SurvivorWaveEvent.Magnet:
                    AttractAllOrbs();
                    break;
                case SurvivorWaveEvent.Treasure:
                    Vector2 offset = SurvivorMath.FromAngle(World.Random.Value() * SurvivorMath.Tau) * TreasureDistance;
                    World.Orbs.Spawn(SurvivorArena.ClampInside(player.Position + offset, 80f), progression.ExperienceToNextLevel);
                    break;
            }

            hud!.ShowBanner(SurvivorLocalization.WaveEventShout(waveEvent), UiPalette.Accent);
            World.Sounds.Play(SurvivorSound.WaveEvent);
        }

        private void PushEnemiesAway(Rgba color)
        {
            Vector2 center = player.Position;
            World.Enemies.EnemiesWithin(center, LevelUpRadius, enemyQuery);
            foreach (SurvivorEnemyBase enemy in enemyQuery)
                enemy.RepulseFrom(center, LevelUpRepulse);

            SurvivorBurst.Spawn(World, center, LevelUpRadius, color, 0.5f);
        }

        private void LevelUpBurst()
        {
            PushEnemiesAway(LevelUpColor);
            Shout(SurvivorLocalization.Text("LEVEL UP!", "NIVEAU SUPÉRIEUR !"), LevelUpColor);
            player.Shake(0.3f);
            World.Sounds.Play(SurvivorSound.LevelUp);
        }

        private void Detonate(Vector2 center)
        {
            World.Enemies.EnemiesWithin(center, BombRadius, enemyQuery);
            foreach (SurvivorEnemyBase enemy in enemyQuery)
            {
                if (!enemy.IsAlive)
                    continue;

                enemy.RepulseFrom(center, LevelUpRepulse);
                enemy.TakeDamage(BombDamage, critical: true);
            }

            World.Sounds.PlayAt(SurvivorSound.Explosion, center);
            SurvivorBurst.Spawn(World, center, BombRadius, BombColor, 0.6f);
            Shout("BOOM!", BombColor);
            player.Shake(0.9f);
        }

        private void AttractAllOrbs()
        {
            World.Orbs.AttractAll();
        }

        private void Shout(string text, Rgba color)
        {
            World.Texts.Shout(player.Position, text, color);
        }
    }
}

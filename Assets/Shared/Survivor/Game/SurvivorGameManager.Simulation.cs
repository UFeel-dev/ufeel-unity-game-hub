using System;
using System.Linq;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public sealed partial class SurvivorGameManager
    {
        private const string SimulationArgument = "--survivor-sim";
        private const float SimulationSpeed = 2f;
        private const float SimulationCastInterval = 1.3f;
        private const float SimulationReportInterval = 30f;
        private const float SimulationDangerRadius = 260f;
        private const float SimulationHomeRange = 5000f;
        private const float SimulationMaxSeconds = 1200f;
        private const int SimulationSpellTarget = 6;

        private bool isSimulation;
        private float simulationCastTimer;
        private float simulationReportTimer;

        private async void StartSimulation()
        {
            isSimulation = true;
            perfOverlay!.Visible = false;
            debugSpeed = SimulationSpeed;
            BeginRunState();
            await spellController.BeginRunAsync(listen: false);
            HubServices.Log.Info($"Survivor simulation: {stage.Id}");
        }

        private void TickSimulation(float deltaTime)
        {
            if (state == SurvivorGameState.UpgradeSelection && currentUpgradeChoices.Count > 0)
            {
                CompleteUpgrade(SimulationChoice());
                return;
            }

            if (!IsPlaying)
                return;

            player.SimulatedMovement = SimulationMovement();
            simulationCastTimer -= deltaTime;
            if (simulationCastTimer <= 0f && spellController.SimulateVoiceCast(player.Position))
                simulationCastTimer = SimulationCastInterval;

            simulationReportTimer -= deltaTime;
            if (simulationReportTimer <= 0f)
            {
                simulationReportTimer = SimulationReportInterval;
                HubServices.Log.Info(FormattableString.Invariant(
                    $"[{SurvivorLocalization.Time((int)score.SurvivalTime)}] level {progression.Level} | health {playerHealth.CurrentHealth}/{playerHealth.MaxHealth} | alive {World.Enemies.Count} | kills {score.EnemiesDefeated} | boss {(IsBossFight ? $"{boss!.CurrentHealth}/{boss.MaxHealth}" : "-")}"));
            }

            if (score.SurvivalTime >= SimulationMaxSeconds)
                EndRun(victory: false);
        }

        private int SimulationChoice()
        {
            int best = 0;
            int bestScore = int.MinValue;
            bool wantsSpells = spellController.BaseSpellDefinitions.Count(spell => spellController.SpellLevel(spell.Id) > 0) < SimulationSpellTarget;
            for (int i = 0; i < currentUpgradeChoices.Count; i++)
            {
                int value = currentUpgradeChoices[i].Effect switch
                {
                    SurvivorEvolutionUpgradeEffect => 5,
                    SurvivorUnlockSpellUpgradeEffect when wantsSpells => 4,
                    SurvivorSpellLevelUpgradeEffect => 3,
                    SurvivorUnlockSpellUpgradeEffect => 2,
                    _ => 1,
                };
                if (value > bestScore)
                {
                    best = i;
                    bestScore = value;
                }
            }

            return best;
        }

        private Vector2 SimulationMovement()
        {
            Vector2 position = player.Position;
            Vector2 away = Vector2.Zero;
            World.Enemies.EnemiesWithin(position, SimulationDangerRadius, enemyQuery);
            foreach (SurvivorEnemyBase enemy in enemyQuery)
            {
                Vector2 offset = position - enemy.Position;
                float distance = Math.Max(1f, offset.Length());
                away += offset / (distance * distance);
            }

            Vector2 circle = position.LengthSquared() < 1f ? SurvivorMath.Right : position.Orthogonal().Normalized();
            Vector2 home = -position / SimulationHomeRange;
            Vector2 direction = (away * 4000f) + (circle * 0.4f) + home;
            return direction.LengthSquared() < 0.0001f ? Vector2.Zero : direction.Normalized();
        }

        private void EndSimulation(bool victory)
        {
            HubServices.Log.Info(FormattableString.Invariant(
                $"Survivor simulation {(victory ? "won" : "lost")} at {SurvivorLocalization.Time((int)score.SurvivalTime)} | level {progression.Level} | kills {score.EnemiesDefeated} | elites {elitesDefeated} | bosses {bossesDefeated}"));
            foreach ((string spellId, SurvivorSpellStats.Entry spell) in SpellStats.ByDamage)
                HubServices.Log.Info(FormattableString.Invariant($"  {spellId}: {spell.Damage} damage, {spell.Kills} kills, {spell.Casts} casts"));

            GameFlow.Quit();
        }
    }
}

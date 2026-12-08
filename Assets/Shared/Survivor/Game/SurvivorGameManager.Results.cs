using System.Collections.Generic;
using System.Linq;
using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Survivor
{
    public sealed partial class SurvivorGameManager
    {
        private readonly Dictionary<string, (SurvivorEnemyDefinition Definition, int Kills)> runEnemies = new();
        private readonly Dictionary<SurvivorEliteModifier, int> runElites = new();

        public static string EliteId(SurvivorEliteModifier modifier) => $"elite_{modifier.ToString().ToLowerInvariant()}";

        private void RecordEncounter(SurvivorEnemyDefinition definition, int kills)
        {
            if (runEnemies.TryGetValue(definition.Id, out (SurvivorEnemyDefinition Definition, int Kills) entry))
                runEnemies[definition.Id] = (definition.Tier > entry.Definition.Tier ? definition : entry.Definition, entry.Kills + kills);
            else
                runEnemies[definition.Id] = (definition, kills);
        }

        private void RecordElite(SurvivorEliteModifier modifier, int kills)
        {
            runElites[modifier] = runElites.GetValueOrDefault(modifier) + kills;
        }

        private SurvivorRunResult FinishRun(bool victory)
        {
            SurvivorStatsSnapshot snapshot = CreateStatsSnapshot();
            spellController.EndRun();
            state = SurvivorGameState.GameOver;
            ClearRunEntities();
            music.Layered = false;
            hud!.SetVisible(false);
            int seconds = SurvivorMath.FloorToInt(score.SurvivalTime);
            bool isNewBest = SurvivorRecords.Submit(score.Score, seconds);
            int essence = AwardEssence(victory, seconds);

            Dictionary<string, int> encounters = runEnemies.ToDictionary(entry => entry.Key, entry => entry.Value.Kills);
            foreach ((SurvivorEliteModifier modifier, int kills) in runElites)
                encounters[EliteId(modifier)] = kills;

            SurvivorMetaProgress.RecordEncounters(encounters);
            SurvivorMetaProgress.RecordSpells(SpellStats.ByDamage.Select(entry => (entry.SpellId, entry.Stats.Casts, entry.Stats.Kills)));
            SpeechLanguage language = HubServices.UFeel.SpeechLanguage;
            List<SurvivorEnemyTally> enemies = runEnemies.Values
                .Where(entry => entry.Kills > 0)
                .OrderByDescending(entry => entry.Definition.Tier == SurvivorEnemyTier.Boss)
                .ThenByDescending(entry => entry.Kills)
                .Select(entry => new SurvivorEnemyTally(entry.Definition.DisplayNameFor(language), entry.Definition.Tier, entry.Kills))
                .ToList();
            runEnemies.Clear();
            runElites.Clear();

            SurvivorRunOutcome outcome = SurvivorRunOutcome.Defeat;
            if (victory)
                outcome = SurvivorRunOutcome.Victory;
            else if (stage.Endless)
                outcome = SurvivorRunOutcome.RunOver;

            return new SurvivorRunResult(
                outcome,
                StageName(stage),
                snapshot.Score,
                seconds,
                snapshot.Kills,
                snapshot.Level,
                essence,
                isNewBest,
                snapshot.Spells,
                enemies);
        }

        private void EndRun(bool victory)
        {
            if (isSimulation)
            {
                EndSimulation(victory);
                return;
            }

            SurvivorRunResult result = FinishRun(victory);
            OpenResults(result);
            World.Sounds.Play(victory ? SurvivorSound.Victory : SurvivorSound.Defeat);
        }

        private void AbandonRun()
        {
            FinishRun(false);
            OpenMainMenu();
        }

        private void OpenResults(SurvivorRunResult result)
        {
            resultsScreen = ui.Results(result);
            OpenScreen(resultsScreen, selection =>
            {
                resultsScreen = null;
                CloseScreen();
                if (selection == SurvivorResultsChoice.Retry)
                    StartGame();
                else
                    OpenMainMenu();
            });
        }
    }
}

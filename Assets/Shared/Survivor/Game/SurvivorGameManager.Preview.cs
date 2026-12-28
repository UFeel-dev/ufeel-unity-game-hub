using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed partial class SurvivorGameManager
    {
        private const string PreviewArgument = "--survivor-preview=";
        private const int PreviewSpellCount = 7;

        private async void StartPreview(string request)
        {
            string[] parts = request.Split(':', 2);
            string screen = parts[0];
            int index = parts.Length > 1 && int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) ? parsed : 0;
            switch (screen)
            {
                case "menu":
                    OpenMainMenu();
                    return;
                case "stages":
                    OpenStageSelect(OpenMainMenu);
                    return;
                case "shop":
                    OpenShop(OpenMainMenu);
                    return;
                case "bestiary":
                    OpenBestiary(OpenMainMenu, true, index);
                    return;
                case "spellbook":
                    OpenSpellbook(OpenMainMenu, true, index);
                    return;
                case "menu-debug":
                    OpenMainMenu();
                    menuDebugTab = index;
                    OpenMenuDebug();
                    return;
                case "settings":
                    OpenScreen(ui.Settings(), _ => OpenMainMenu());
                    return;
            }

            BeginRunState();
            debugGodMode = true;
            await spellController.BeginRunAsync(listen: false);
            spawnDirector.SpawningEnabled = screen != "boss";
            int spellCount = screen is "hud" or "pause" or "results" or "stats" && index > 0 ? index : PreviewSpellCount;
            foreach (SurvivorSpellDefinition spell in spellController.BaseSpellDefinitions)
            {
                if (spellController.SpellLevel(spell.Id) == 0 && spellController.CanUnlockSpell(spell.Id) && CountUnlocked() < spellCount)
                    spellController.UnlockSpell(spell.Id);
            }

            if (screen != "boss")
                spellController.UnlockAllEvolutions();

            switch (screen)
            {
                case "stats":
                    PauseGame();
                    OpenScreen(ui.Stats(CreateStatsSnapshot()), _ => OpenPauseMenu());
                    break;
                case "upgrade":
                    CollectExperience(progression.ExperienceToNextLevel - progression.Experience);
                    break;
                case "results":
                    hud!.SetVisible(false);
                    OpenScreen(ui.Results(PreviewResult()), _ => OpenMainMenu());
                    break;
                case "debug":
                    debugTab = index;
                    OpenDebugMenu();
                    break;
                case "hud":
                    OnCastDenied(spellController.BaseSpellDefinitions.First());
                    break;
                case "pause":
                    PauseGame();
                    break;
                case "boss":
                    bossWarned = true;
                    bossIndex = index + 1;
                    if (stage.BossAt(index) is SurvivorEnemyDefinition definition)
                        boss = spawnDirector.SpawnBoss(definition) as SurvivorBossBase;

                    if (boss != null)
                        boss.Position = player.Position + new Vector2(260f, -60f);
                    break;
            }
        }

        private SurvivorRunResult PreviewResult()
        {
            SurvivorStatsSnapshot snapshot = CreateStatsSnapshot();
            List<SurvivorSpellLine> spells = snapshot.Spells
                .Select((spell, i) => spell with { Damage = 1200 / (i + 1), Kills = 160 / (i + 1), Casts = 40 / (i + 1) })
                .ToList();
            List<SurvivorEnemyTally> enemies = new()
            {
                new("Grove Warden", SurvivorEnemyTier.Boss, 1),
                new("Chaser", SurvivorEnemyTier.Fodder, 182),
                new("Bat", SurvivorEnemyTier.Fodder, 96),
                new("Brute", SurvivorEnemyTier.Regular, 41),
                new("Spitter", SurvivorEnemyTier.Regular, 23),
                new("Big chaser", SurvivorEnemyTier.Heavy, 7),
            };
            return new SurvivorRunResult(SurvivorRunOutcome.Victory, stage.DisplayName, 48210, 600, 349, 23, 64, true, spells, enemies);
        }

        private int CountUnlocked()
        {
            int count = 0;
            foreach (SurvivorSpellDefinition spell in spellController.SpellDefinitions)
            {
                if (spellController.SpellLevel(spell.Id) > 0)
                    count++;
            }

            return count;
        }
    }
}

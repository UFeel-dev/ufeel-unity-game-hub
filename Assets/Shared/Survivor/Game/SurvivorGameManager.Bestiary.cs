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
        private const float DefaultPreviewRadius = 16f;
        private const float BossPreviewScale = 0.9f;

        private static readonly SurvivorEliteModifier[] EliteModifiers = (SurvivorEliteModifier[])Enum.GetValues(typeof(SurvivorEliteModifier));

        private static readonly SurvivorEnemyTier[] BestiaryTiers = { SurvivorEnemyTier.Fodder, SurvivorEnemyTier.Regular, SurvivorEnemyTier.Heavy };

        private void OpenBestiary(Action back, bool revealAll = false, int page = 0)
        {
            ISurvivorBestiaryScreen screen = ui.Bestiary(BestiaryPages(revealAll), page);
            OpenScreen(screen, _ => back());
            reopenScreen = () => OpenBestiary(back, revealAll, screen.Page);
        }

        private string BestiaryProgress()
        {
            List<string> ids = BestiaryEnemies().Select(enemy => enemy.Id).Concat(EliteModifiers.Select(EliteId)).ToList();
            int known = ids.Count(SurvivorMetaProgress.HasMet);
            return $"{known.ToString(CultureInfo.InvariantCulture)}/{ids.Count.ToString(CultureInfo.InvariantCulture)}";
        }

        private IEnumerable<SurvivorEnemyDefinition> BestiaryEnemies()
        {
            HashSet<string> seen = new();
            IEnumerable<SurvivorEnemyDefinition> bosses = SurvivorStages.All.SelectMany(stage => stage.BossCycle.Prepend(stage.Boss)).OfType<SurvivorEnemyDefinition>();
            return spawnDirector.EnemyTypes.Concat(spawnDirector.SummonedTypes).Concat(bosses).Where(enemy => seen.Add(enemy.Id));
        }

        private List<SurvivorBestiaryPage> BestiaryPages(bool revealAll)
        {
            List<SurvivorEnemyDefinition> enemies = BestiaryEnemies().ToList();
            List<SurvivorBestiaryPage> pages = new();
            foreach (SurvivorEnemyTier tier in BestiaryTiers)
            {
                List<SurvivorBestiaryEntry> entries = enemies.Where(enemy => enemy.Tier == tier).Select(enemy => EnemyEntry(enemy, revealAll)).ToList();
                if (entries.Count > 0)
                    pages.Add(new SurvivorBestiaryPage(TierTitle(tier), entries));
            }

            Func<SurvivorEnemyBase>? eliteBase = spawnDirector.EnemyTypes.Count > 0 ? spawnDirector.EnemyTypes[0].Create : null;
            List<SurvivorBestiaryEntry> elites = EliteModifiers.Select(modifier => EliteEntry(modifier, eliteBase, revealAll)).ToList();
            pages.Add(new SurvivorBestiaryPage("Elites", elites));
            List<SurvivorBestiaryEntry> bosses = enemies.Where(enemy => enemy.Tier == SurvivorEnemyTier.Boss).Select(enemy => EnemyEntry(enemy, revealAll)).ToList();
            pages.Add(new SurvivorBestiaryPage("Bosses", bosses));
            return pages;
        }

        private static string TierTitle(SurvivorEnemyTier tier)
        {
            return tier switch
            {
                SurvivorEnemyTier.Fodder => "Swarm",
                SurvivorEnemyTier.Regular => "Regular",
                _ => "Heavy",
            };
        }

        private static SurvivorBestiaryEntry EnemyEntry(SurvivorEnemyDefinition enemy, bool revealAll)
        {
            if (!revealAll && !SurvivorMetaProgress.HasMet(enemy.Id))
                return new SurvivorBestiaryEntry(enemy.DisplayName, false, string.Empty, string.Empty, Array.Empty<(string, string, Rgba)>(), null, 1f);

            List<(string Caption, string Value, Rgba Tint)> tiles = new();
            float radius = DefaultPreviewRadius;
            if (enemy.Create?.Invoke() is SurvivorEnemyBase root)
            {
                tiles.Add(("health", Whole(root.Health.StartingMaxHealth), UiPalette.Text));
                tiles.Add(("damage", Whole(root.ContactDamage), UiPalette.Text));
                if (Speed(root) is float speed)
                    tiles.Add(("speed", Whole(speed), UiPalette.Text));

                if (root.Armor > 0)
                    tiles.Add(("armor", Whole(root.Armor), UiPalette.Text));

                tiles.Add(("XP", Whole(root.ExperienceReward), UiPalette.Text));
                radius = Math.Max(4f, root.BodyRadius);
            }

            tiles.Add(("kills", Whole(SurvivorMetaProgress.KillsOf(enemy.Id)), UiPalette.Text));
            return new SurvivorBestiaryEntry(enemy.DisplayName, true, enemy.Ability, enemy.Counter, tiles, enemy.Create, enemy.Tier == SurvivorEnemyTier.Boss ? BossPreviewScale : Math.Clamp(100f / radius, 0.8f, 5f));
        }

        private static SurvivorBestiaryEntry EliteEntry(SurvivorEliteModifier modifier, Func<SurvivorEnemyBase>? create, bool revealAll)
        {
            string name = SurvivorElites.Name(modifier);
            string id = EliteId(modifier);
            if (!revealAll && !SurvivorMetaProgress.HasMet(id))
                return new SurvivorBestiaryEntry(name, false, string.Empty, string.Empty, Array.Empty<(string, string, Rgba)>(), null, 1f);

            (string ability, string counter) = modifier switch
            {
                SurvivorEliteModifier.Swift => ("50% faster than other elites.", string.Empty),
                SurvivorEliteModifier.Armored => ("+2 armor. Barely knocked back.", "High-damage hits."),
                SurvivorEliteModifier.Vampiric => ("Regenerates 3% health per second once hurt.", "Burst it down."),
                SurvivorEliteModifier.Volatile => ("Explodes on death after a short warning.", "Leave the ring."),
                SurvivorEliteModifier.Splitting => ("Splits into 2 copies on death.", "Area spells."),
                _ => ("Below half health, faster and hits twice as often.", "Finish it fast."),
            };
            float speed = SurvivorElites.SpeedMultiplier * (modifier == SurvivorEliteModifier.Swift ? 1.5f : 1f);
            List<(string Caption, string Value, Rgba Tint)> tiles = new()
            {
                ("health", $"x{Whole(SurvivorElites.HealthMultiplier)}", UiPalette.Text),
                ("damage", $"+{Whole(SurvivorElites.ExtraDamage)}", UiPalette.Text),
                ("speed", $"x{speed.ToString("0.##", CultureInfo.InvariantCulture)}", UiPalette.Text),
                ("XP", $"x{Whole(SurvivorElites.ExperienceMultiplier)}", UiPalette.Text),
                (string.Empty, "Drops a chest", UiPalette.Warning),
                ("kills", Whole(SurvivorMetaProgress.KillsOf(id)), UiPalette.Text),
            };
            return new SurvivorBestiaryEntry(name, true, ability, counter, tiles, create, 2.5f, SurvivorElites.Color(modifier));
        }

        private static float? Speed(SurvivorEnemyBase enemy)
        {
            System.Reflection.PropertyInfo? property = enemy.GetType().GetProperty("Speed") ?? enemy.GetType().GetProperty("ApproachSpeed");
            return property?.GetValue(enemy) is float speed ? speed : null;
        }

        private static string Whole(float value) => SurvivorMath.RoundToInt(value).ToString(CultureInfo.InvariantCulture);
    }
}

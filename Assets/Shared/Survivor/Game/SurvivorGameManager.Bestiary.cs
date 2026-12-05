using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GameHub.Common;
using GameHub.Platform;
using UFeel;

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
            SpeechLanguage language = HubServices.UFeel.SpeechLanguage;
            List<SurvivorEnemyDefinition> enemies = BestiaryEnemies().ToList();
            List<SurvivorBestiaryPage> pages = new();
            foreach (SurvivorEnemyTier tier in BestiaryTiers)
            {
                List<SurvivorBestiaryEntry> entries = enemies.Where(enemy => enemy.Tier == tier).Select(enemy => EnemyEntry(enemy, language, revealAll)).ToList();
                if (entries.Count > 0)
                    pages.Add(new SurvivorBestiaryPage(TierTitle(tier), entries));
            }

            Func<SurvivorEnemyBase>? eliteBase = spawnDirector.EnemyTypes.Count > 0 ? spawnDirector.EnemyTypes[0].Create : null;
            List<SurvivorBestiaryEntry> elites = EliteModifiers.Select(modifier => EliteEntry(modifier, eliteBase, revealAll)).ToList();
            pages.Add(new SurvivorBestiaryPage(SurvivorLocalization.Text("Elites", "Élites"), elites));
            List<SurvivorBestiaryEntry> bosses = enemies.Where(enemy => enemy.Tier == SurvivorEnemyTier.Boss).Select(enemy => EnemyEntry(enemy, language, revealAll)).ToList();
            pages.Add(new SurvivorBestiaryPage(SurvivorLocalization.Text("Bosses", "Boss"), bosses));
            return pages;
        }

        private static string TierTitle(SurvivorEnemyTier tier)
        {
            return tier switch
            {
                SurvivorEnemyTier.Fodder => SurvivorLocalization.Text("Swarm", "Nuée"),
                SurvivorEnemyTier.Regular => SurvivorLocalization.Text("Regular", "Standard"),
                _ => SurvivorLocalization.Text("Heavy", "Lourds"),
            };
        }

        private static SurvivorBestiaryEntry EnemyEntry(SurvivorEnemyDefinition enemy, SpeechLanguage language, bool revealAll)
        {
            string name = enemy.DisplayNameFor(language);
            if (!revealAll && !SurvivorMetaProgress.HasMet(enemy.Id))
                return new SurvivorBestiaryEntry(name, false, string.Empty, string.Empty, Array.Empty<(string, string, Rgba)>(), null, 1f);

            List<(string Caption, string Value, Rgba Tint)> tiles = new();
            float radius = DefaultPreviewRadius;
            if (enemy.Create?.Invoke() is SurvivorEnemyBase root)
            {
                tiles.Add((SurvivorLocalization.Text("Health", "Vie"), Whole(root.Health.StartingMaxHealth), UiPalette.Accent));
                tiles.Add((SurvivorLocalization.Text("Damage", "Dégâts"), Whole(root.ContactDamage), UiPalette.Danger));
                if (Speed(root) is float speed)
                    tiles.Add((SurvivorLocalization.Text("Speed", "Vitesse"), Whole(speed), UiPalette.Text));

                if (root.Armor > 0)
                    tiles.Add((SurvivorLocalization.Text("Armor", "Armure"), Whole(root.Armor), UiPalette.Text));

                tiles.Add(("XP", Whole(root.ExperienceReward), UiPalette.Warning));
                radius = Math.Max(4f, root.BodyRadius);
            }

            tiles.Add((SurvivorLocalization.Text("Kills", "Éliminations"), Whole(SurvivorMetaProgress.KillsOf(enemy.Id)), UiPalette.Text));
            return new SurvivorBestiaryEntry(name, true, enemy.AbilityFor(language), enemy.CounterFor(language), tiles, enemy.Create, enemy.Tier == SurvivorEnemyTier.Boss ? BossPreviewScale : Math.Clamp(100f / radius, 0.8f, 5f));
        }

        private static SurvivorBestiaryEntry EliteEntry(SurvivorEliteModifier modifier, Func<SurvivorEnemyBase>? create, bool revealAll)
        {
            string name = SurvivorElites.Name(modifier);
            string id = EliteId(modifier);
            if (!revealAll && !SurvivorMetaProgress.HasMet(id))
                return new SurvivorBestiaryEntry(name, false, string.Empty, string.Empty, Array.Empty<(string, string, Rgba)>(), null, 1f);

            (string ability, string counter) = modifier switch
            {
                SurvivorEliteModifier.Swift => (SurvivorLocalization.Text("50% faster than other elites.", "50 % plus rapide que les autres élites."), string.Empty),
                SurvivorEliteModifier.Armored => (SurvivorLocalization.Text("+2 armor. Barely knocked back.", "+2 d'armure. Presque insensible au recul."), SurvivorLocalization.Text("High-damage hits.", "Coups puissants.")),
                SurvivorEliteModifier.Vampiric => (SurvivorLocalization.Text("Regenerates 3% health per second once hurt.", "Régénère 3 % de sa vie par seconde une fois blessé."), SurvivorLocalization.Text("Burst it down.", "Abattez-le d'un coup.")),
                SurvivorEliteModifier.Volatile => (SurvivorLocalization.Text("Explodes on death after a short warning.", "Explose à sa mort après un court avertissement."), SurvivorLocalization.Text("Leave the ring.", "Sortez du cercle.")),
                SurvivorEliteModifier.Splitting => (SurvivorLocalization.Text("Splits into 2 copies on death.", "Se divise en 2 copies à sa mort."), SurvivorLocalization.Text("Area spells.", "Sorts de zone.")),
                _ => (SurvivorLocalization.Text("Below half health, faster and hits twice as often.", "Sous la moitié de sa vie, plus rapide et frappe deux fois plus souvent."), SurvivorLocalization.Text("Finish it fast.", "Achevez-le vite.")),
            };
            float speed = SurvivorElites.SpeedMultiplier * (modifier == SurvivorEliteModifier.Swift ? 1.5f : 1f);
            List<(string Caption, string Value, Rgba Tint)> tiles = new()
            {
                (SurvivorLocalization.Text("Health", "Vie"), $"x{Whole(SurvivorElites.HealthMultiplier)}", UiPalette.Accent),
                (SurvivorLocalization.Text("Damage", "Dégâts"), $"+{Whole(SurvivorElites.ExtraDamage)}", UiPalette.Danger),
                (SurvivorLocalization.Text("Speed", "Vitesse"), $"x{speed.ToString("0.##", CultureInfo.InvariantCulture)}", UiPalette.Text),
                ("XP", $"x{Whole(SurvivorElites.ExperienceMultiplier)}", UiPalette.Warning),
                (SurvivorLocalization.Text("Drop", "Butin"), SurvivorLocalization.Text("Chest", "Coffre"), UiPalette.Warning),
                (SurvivorLocalization.Text("Kills", "Éliminations"), Whole(SurvivorMetaProgress.KillsOf(id)), UiPalette.Text),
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

using System;
using System.Collections.Generic;
using System.Globalization;
using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Survivor
{
    public static class SurvivorLocalization
    {
        public static bool IsFrench => HubServices.UFeel.SpeechLanguage == SpeechLanguage.French;

        public static string Text(string english, string french)
        {
            return IsFrench ? french : english;
        }

        public static string Time(int seconds)
        {
            return $"{(seconds / 60).ToString("00", CultureInfo.InvariantCulture)}:{(seconds % 60).ToString("00", CultureInfo.InvariantCulture)}";
        }

        public static string MetaName(SurvivorMetaUpgrade upgrade)
        {
            return upgrade switch
            {
                SurvivorMetaUpgrade.Vitality => Text("Vitality", "Vitalité"),
                SurvivorMetaUpgrade.Might => Text("Might", "Puissance"),
                SurvivorMetaUpgrade.Focus => Text("Focus", "Concentration"),
                SurvivorMetaUpgrade.Reach => Text("Reach", "Portée"),
                SurvivorMetaUpgrade.Wisdom => Text("Wisdom", "Sagesse"),
                SurvivorMetaUpgrade.Greed => Text("Greed", "Avidité"),
                SurvivorMetaUpgrade.SecondChance => Text("Second chance", "Seconde chance"),
                SurvivorMetaUpgrade.Reroll => Text("Shuffle", "Mélange"),
                _ => "Arsenal",
            };
        }

        public static string MetaEffect(SurvivorMetaUpgrade upgrade, int ranks)
        {
            int count = SurvivorMath.RoundToInt(SurvivorMetaProgress.Amount(upgrade) * ranks);
            int percent = SurvivorMath.RoundToInt(SurvivorMetaProgress.Amount(upgrade) * ranks * 100f);
            return upgrade switch
            {
                SurvivorMetaUpgrade.Vitality => Text($"+{count} health", $"+{count} PV"),
                SurvivorMetaUpgrade.Might => Text($"+{percent}% damage", $"+{percent} % de dégâts"),
                SurvivorMetaUpgrade.Focus => Text($"-{percent}% cooldown", $"-{percent} % de recharge"),
                SurvivorMetaUpgrade.Reach => Text($"+{percent}% pickup range", $"+{percent} % de ramassage"),
                SurvivorMetaUpgrade.Wisdom => Text($"+{percent}% XP", $"+{percent} % d'XP"),
                SurvivorMetaUpgrade.Greed => Text($"+{percent}% essence", $"+{percent} % d'essence"),
                SurvivorMetaUpgrade.SecondChance => Text(Plural(count, "revive", "revives"), Plural(count, "résurrection", "résurrections")),
                SurvivorMetaUpgrade.Reroll => Text(Plural(count, "shuffle per run", "shuffles per run"), Plural(count, "mélange par partie", "mélanges par partie")),
                _ => Text(Plural(count, "starting spell", "starting spells"), Plural(count, "sort de départ", "sorts de départ")),
            };
        }

        public static string Plural(int count, string one, string many)
        {
            return $"{count} {(count == 1 ? one : many)}";
        }

        public static string StatName(SurvivorStat stat)
        {
            return stat switch
            {
                SurvivorStat.MoveSpeed => Text("Move speed", "Vitesse"),
                SurvivorStat.Damage => Text("Damage", "Dégâts"),
                SurvivorStat.CooldownReduction => Text("Cooldown", "Recharge"),
                SurvivorStat.PickupRange => Text("Pickup range", "Ramassage"),
                SurvivorStat.OrbPull => Text("Orb pull", "Attraction"),
                SurvivorStat.Area => Text("Area", "Zone"),
                SurvivorStat.ProjectileSpeed => Text("Projectile speed", "Vitesse des tirs"),
                SurvivorStat.Piercing => Text("Piercing", "Pénétration"),
                SurvivorStat.CriticalChance => Text("Critical chance", "Coup critique"),
                _ => throw new ArgumentOutOfRangeException(nameof(stat), stat, null),
            };
        }

        public static string BestLine()
        {
            if (SurvivorRecords.BestScore == 0 && SurvivorRecords.BestSeconds == 0)
                return string.Empty;

            string time = Time(SurvivorRecords.BestSeconds);
            return Text($"Best {SurvivorRecords.BestScore} - {time}", $"Record {SurvivorRecords.BestScore} - {time}");
        }

        public static string WaveLabel(int wave, bool isBreak, SurvivorWaveEvent waveEvent)
        {
            string label = $"{Text("Wave", "Vague")} {wave}";
            if (isBreak)
                label += Text(" - break", " - accalmie");

            bool showEvent = waveEvent == SurvivorWaveEvent.DoubleExperience || (isBreak && waveEvent != SurvivorWaveEvent.None);
            return showEvent ? $"{label} - {WaveEventName(waveEvent)}" : label;
        }

        public static string WaveEventName(SurvivorWaveEvent waveEvent)
        {
            return waveEvent switch
            {
                SurvivorWaveEvent.Magnet => Text("magnet", "aimant"),
                SurvivorWaveEvent.Treasure => Text("treasure", "tr\u00e9sor"),
                SurvivorWaveEvent.DoubleExperience => Text("double XP", "XP double"),
                _ => string.Empty,
            };
        }

        public static string WaveEventShout(SurvivorWaveEvent waveEvent)
        {
            string name = WaveEventName(waveEvent).ToUpperInvariant();
            return Text($"{name}!", $"{name} !");
        }

        public static string ComboMilestone(int count)
        {
            string title = count switch
            {
                < 25 => Text("NICE!", "PAS MAL !"),
                < 50 => Text("SPICY!", "\u00c7A CHAUFFE !"),
                < 100 => Text("RAMPAGE!", "CARNAGE !"),
                < 200 => Text("UNSTOPPABLE!", "INARR\u00caTABLE !"),
                _ => Text("ARCHMAGE!", "ARCHIMAGE !"),
            };
            return $"{title} x{count}";
        }

        public static string RarityName(SurvivorUpgradeRarity rarity)
        {
            return rarity switch
            {
                SurvivorUpgradeRarity.Common => Text("Common", "Commun"),
                SurvivorUpgradeRarity.Uncommon => Text("Uncommon", "Peu commun"),
                SurvivorUpgradeRarity.Rare => "Rare",
                SurvivorUpgradeRarity.Epic => Text("Epic", "Épique"),
                _ => Text("Legendary", "Légendaire"),
            };
        }

        public static Rgba RarityColor(SurvivorUpgradeRarity rarity)
        {
            return rarity switch
            {
                SurvivorUpgradeRarity.Common => new Rgba(0.7f, 0.75f, 0.8f),
                SurvivorUpgradeRarity.Uncommon => new Rgba(0.35f, 0.85f, 0.48f),
                SurvivorUpgradeRarity.Rare => new Rgba(0.35f, 0.68f, 1f),
                SurvivorUpgradeRarity.Epic => new Rgba(0.76f, 0.48f, 1f),
                SurvivorUpgradeRarity.Legendary => new Rgba(1f, 0.75f, 0.24f),
                _ => Rgba.White,
            };
        }

        public static string StatValue(SurvivorStat stat, float bonus)
        {
            if (SurvivorRunStats.IsWhole(stat))
                return SurvivorMath.RoundToInt(bonus).ToString(CultureInfo.InvariantCulture);

            string sign = stat == SurvivorStat.CooldownReduction ? "-" : "+";
            return $"{sign}{SurvivorMath.RoundToInt(bonus * 100f).ToString(CultureInfo.InvariantCulture)}%";
        }
    }
}

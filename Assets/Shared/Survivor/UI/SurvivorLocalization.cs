using System;
using System.Collections.Generic;
using System.Globalization;
using GameHub.Common;

namespace GameHub.Survivor
{
    public static class SurvivorLocalization
    {
        public static string Time(int seconds)
        {
            return $"{(seconds / 60).ToString("00", CultureInfo.InvariantCulture)}:{(seconds % 60).ToString("00", CultureInfo.InvariantCulture)}";
        }

        public static string MetaName(SurvivorMetaUpgrade upgrade)
        {
            return upgrade switch
            {
                SurvivorMetaUpgrade.Vitality => "Vitality",
                SurvivorMetaUpgrade.Might => "Might",
                SurvivorMetaUpgrade.Focus => "Focus",
                SurvivorMetaUpgrade.Reach => "Reach",
                SurvivorMetaUpgrade.Wisdom => "Wisdom",
                SurvivorMetaUpgrade.Greed => "Greed",
                SurvivorMetaUpgrade.SecondChance => "Second chance",
                SurvivorMetaUpgrade.Reroll => "Shuffle",
                _ => "Arsenal",
            };
        }

        public static string MetaEffect(SurvivorMetaUpgrade upgrade, int ranks)
        {
            int count = SurvivorMath.RoundToInt(SurvivorMetaProgress.Amount(upgrade) * ranks);
            int percent = SurvivorMath.RoundToInt(SurvivorMetaProgress.Amount(upgrade) * ranks * 100f);
            return upgrade switch
            {
                SurvivorMetaUpgrade.Vitality => $"+{count} health",
                SurvivorMetaUpgrade.Might => $"+{percent}% damage",
                SurvivorMetaUpgrade.Focus => $"-{percent}% cooldown",
                SurvivorMetaUpgrade.Reach => $"+{percent}% pickup range",
                SurvivorMetaUpgrade.Wisdom => $"+{percent}% XP",
                SurvivorMetaUpgrade.Greed => $"+{percent}% essence",
                SurvivorMetaUpgrade.SecondChance => Plural(count, "revive", "revives"),
                SurvivorMetaUpgrade.Reroll => Plural(count, "shuffle per run", "shuffles per run"),
                _ => Plural(count, "starting spell", "starting spells"),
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
                SurvivorStat.MoveSpeed => "Move speed",
                SurvivorStat.Damage => "Damage",
                SurvivorStat.CooldownReduction => "Cooldown",
                SurvivorStat.PickupRange => "Pickup range",
                SurvivorStat.OrbPull => "Orb pull",
                SurvivorStat.Area => "Area",
                SurvivorStat.ProjectileSpeed => "Projectile speed",
                SurvivorStat.Piercing => "Piercing",
                SurvivorStat.CriticalChance => "Critical chance",
                _ => throw new ArgumentOutOfRangeException(nameof(stat), stat, null),
            };
        }

        public static string BestLine()
        {
            if (SurvivorRecords.BestScore == 0 && SurvivorRecords.BestSeconds == 0)
                return string.Empty;

            string time = Time(SurvivorRecords.BestSeconds);
            return $"Best {SurvivorRecords.BestScore} - {time}";
        }

        public static string WaveLabel(int wave, bool isBreak, SurvivorWaveEvent waveEvent)
        {
            string label = $"Wave {wave}";
            if (isBreak)
                label += " - break";

            bool showEvent = waveEvent == SurvivorWaveEvent.DoubleExperience || (isBreak && waveEvent != SurvivorWaveEvent.None);
            return showEvent ? $"{label} - {WaveEventName(waveEvent)}" : label;
        }

        public static string WaveEventName(SurvivorWaveEvent waveEvent)
        {
            return waveEvent switch
            {
                SurvivorWaveEvent.Magnet => "magnet",
                SurvivorWaveEvent.Treasure => "treasure",
                SurvivorWaveEvent.DoubleExperience => "double XP",
                _ => string.Empty,
            };
        }

        public static string WaveEventShout(SurvivorWaveEvent waveEvent)
        {
            string name = WaveEventName(waveEvent).ToUpperInvariant();
            return $"{name}!";
        }

        public static string ComboMilestone(int count)
        {
            string title = count switch
            {
                < 25 => "NICE!",
                < 50 => "SPICY!",
                < 100 => "RAMPAGE!",
                < 200 => "UNSTOPPABLE!",
                _ => "ARCHMAGE!",
            };
            return $"{title} x{count}";
        }

        public static string RarityName(SurvivorUpgradeRarity rarity)
        {
            return rarity switch
            {
                SurvivorUpgradeRarity.Common => "Common",
                SurvivorUpgradeRarity.Uncommon => "Uncommon",
                SurvivorUpgradeRarity.Rare => "Rare",
                SurvivorUpgradeRarity.Epic => "Epic",
                _ => "Legendary",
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

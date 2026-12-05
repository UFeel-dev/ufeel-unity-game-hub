using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public enum SurvivorMetaUpgrade
    {
        Vitality,
        Might,
        Focus,
        Reach,
        Wisdom,
        Greed,
        SecondChance,
        Reroll,
        Arsenal,
    }

    public static class SurvivorMetaProgress
    {
        private const string Prefix = "GameHub.Survivor.Meta.";
        private const string EssenceKey = Prefix + "Essence";
        private const string StageKey = Prefix + "Stage";
        private const string ClearedKey = Prefix + "Cleared";
        private const string KillsKey = Prefix + "Kills";
        private const string CastsKey = Prefix + "Casts";
        private const string SpellKillsKey = Prefix + "SpellKills";
        private const string RankKey = Prefix + "Rank.";

        private static readonly HashSet<string> Cleared = new();
        private static readonly Dictionary<SurvivorMetaUpgrade, int> Ranks = new();
        private static readonly Dictionary<string, int> Kills = new();
        private static readonly Dictionary<string, int> Casts = new();
        private static readonly Dictionary<string, int> SpellKills = new();
        private static bool loaded;
        private static int essence;
        private static string lastStage = string.Empty;

        public static int Essence
        {
            get
            {
                Load();
                return essence;
            }
        }

        public static IReadOnlyList<SurvivorMetaUpgrade> Upgrades { get; } = (SurvivorMetaUpgrade[])Enum.GetValues(typeof(SurvivorMetaUpgrade));

        public static string LastStage
        {
            get
            {
                Load();
                return lastStage;
            }

            set
            {
                Load();
                if (lastStage == value)
                    return;

                lastStage = value;
                Save();
            }
        }

        public static int MaxRank(SurvivorMetaUpgrade upgrade)
        {
            return upgrade switch
            {
                SurvivorMetaUpgrade.Might => 4,
                SurvivorMetaUpgrade.SecondChance => 1,
                SurvivorMetaUpgrade.Arsenal => 2,
                _ => 3,
            };
        }

        public static float Amount(SurvivorMetaUpgrade upgrade)
        {
            return upgrade switch
            {
                SurvivorMetaUpgrade.Might => 0.05f,
                SurvivorMetaUpgrade.Focus => 0.03f,
                SurvivorMetaUpgrade.Reach => 0.1f,
                SurvivorMetaUpgrade.Wisdom => 0.08f,
                SurvivorMetaUpgrade.Greed => 0.1f,
                _ => 1f,
            };
        }

        public static int Cost(SurvivorMetaUpgrade upgrade)
        {
            int baseCost = upgrade switch
            {
                SurvivorMetaUpgrade.Vitality => 30,
                SurvivorMetaUpgrade.Might => 25,
                SurvivorMetaUpgrade.Focus => 30,
                SurvivorMetaUpgrade.Reach => 15,
                SurvivorMetaUpgrade.Wisdom => 25,
                SurvivorMetaUpgrade.Greed => 20,
                SurvivorMetaUpgrade.SecondChance => 120,
                SurvivorMetaUpgrade.Reroll => 40,
                _ => 60,
            };
            return baseCost * (Rank(upgrade) + 1);
        }

        public static int Rank(SurvivorMetaUpgrade upgrade)
        {
            Load();
            return Ranks.TryGetValue(upgrade, out int rank) ? rank : 0;
        }

        public static bool CanBuy(SurvivorMetaUpgrade upgrade) => Rank(upgrade) < MaxRank(upgrade) && Essence >= Cost(upgrade);

        public static bool Buy(SurvivorMetaUpgrade upgrade)
        {
            if (!CanBuy(upgrade))
                return false;

            essence -= Cost(upgrade);
            Ranks[upgrade] = Rank(upgrade) + 1;
            Save();
            return true;
        }

        public static void AddEssence(int amount)
        {
            Load();
            essence = Math.Max(0, essence + amount);
            Save();
        }

        public static bool IsCleared(string stageId)
        {
            Load();
            return Cleared.Contains(stageId);
        }

        public static void MarkCleared(string stageId)
        {
            Load();
            if (Cleared.Add(stageId))
                Save();
        }

        public static bool HasMet(string id)
        {
            Load();
            return Kills.ContainsKey(id);
        }

        public static int KillsOf(string id)
        {
            Load();
            return Kills.TryGetValue(id, out int kills) ? kills : 0;
        }

        public static void RecordEncounters(IReadOnlyDictionary<string, int> encounters)
        {
            Load();
            if (encounters.Count == 0)
                return;

            foreach ((string id, int kills) in encounters)
                Kills[id] = KillsOf(id) + kills;

            Save();
        }

        public static bool HasCast(string spellId)
        {
            Load();
            return Casts.ContainsKey(spellId);
        }

        public static int CastsOf(string spellId)
        {
            Load();
            return Casts.TryGetValue(spellId, out int casts) ? casts : 0;
        }

        public static int SpellKillsOf(string spellId)
        {
            Load();
            return SpellKills.TryGetValue(spellId, out int kills) ? kills : 0;
        }

        public static void RecordSpells(IEnumerable<(string SpellId, int Casts, int Kills)> spells)
        {
            Load();
            bool changed = false;
            foreach ((string id, int casts, int kills) in spells)
            {
                Casts[id] = CastsOf(id) + Math.Max(0, casts);
                SpellKills[id] = SpellKillsOf(id) + Math.Max(0, kills);
                changed = true;
            }

            if (changed)
                Save();
        }

        public static bool HasSave => HubServices.Preferences.Has(EssenceKey);

        public static void Import(int savedEssence, string stage, IEnumerable<string> cleared, IReadOnlyDictionary<string, int> ranks, IReadOnlyDictionary<string, int> kills)
        {
            loaded = true;
            essence = Math.Max(0, savedEssence);
            lastStage = stage;
            Cleared.Clear();
            Cleared.UnionWith(cleared);
            Ranks.Clear();
            foreach (SurvivorMetaUpgrade upgrade in Upgrades)
                Ranks[upgrade] = ranks.TryGetValue(upgrade.ToString(), out int rank) ? Math.Clamp(rank, 0, MaxRank(upgrade)) : 0;

            Kills.Clear();
            foreach ((string id, int count) in kills)
                Kills[id] = Math.Max(0, count);

            Save();
        }

        public static void Reload() => loaded = false;

        public static bool IsUnlocked(SurvivorStageDefinition stage)
        {
            return string.IsNullOrEmpty(stage.RequiredStage) || IsCleared(stage.RequiredStage);
        }

        public static void Reset()
        {
            loaded = true;
            essence = 0;
            lastStage = string.Empty;
            Ranks.Clear();
            Cleared.Clear();
            Kills.Clear();
            Casts.Clear();
            SpellKills.Clear();
            Save();
        }

        private static void Load()
        {
            if (loaded)
                return;

            loaded = true;
            IPreferences preferences = HubServices.Preferences;
            essence = Math.Max(0, preferences.GetInt(EssenceKey, 0));
            lastStage = preferences.GetString(StageKey, string.Empty);
            Cleared.Clear();
            foreach (string stage in preferences.GetString(ClearedKey, string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries))
                Cleared.Add(stage);

            Ranks.Clear();
            foreach (SurvivorMetaUpgrade upgrade in Upgrades)
                Ranks[upgrade] = Math.Clamp(preferences.GetInt(RankKey + upgrade, 0), 0, MaxRank(upgrade));

            ReadCounts(preferences.GetString(KillsKey, string.Empty), Kills);
            ReadCounts(preferences.GetString(CastsKey, string.Empty), Casts);
            ReadCounts(preferences.GetString(SpellKillsKey, string.Empty), SpellKills);
        }

        private static void Save()
        {
            IPreferences preferences = HubServices.Preferences;
            preferences.SetInt(EssenceKey, essence);
            preferences.SetString(StageKey, lastStage);
            preferences.SetString(ClearedKey, string.Join(",", Cleared));
            foreach ((SurvivorMetaUpgrade upgrade, int rank) in Ranks)
                preferences.SetInt(RankKey + upgrade, rank);

            preferences.SetString(KillsKey, WriteCounts(Kills));
            preferences.SetString(CastsKey, WriteCounts(Casts));
            preferences.SetString(SpellKillsKey, WriteCounts(SpellKills));
            preferences.Save();
        }

        private static void ReadCounts(string text, Dictionary<string, int> counts)
        {
            counts.Clear();
            foreach (string pair in text.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                int separator = pair.LastIndexOf(':');
                if (separator > 0 && int.TryParse(pair.AsSpan(separator + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out int count))
                    counts[pair.Substring(0, separator)] = Math.Max(0, count);
            }
        }

        private static string WriteCounts(Dictionary<string, int> counts)
        {
            StringBuilder text = new();
            foreach ((string id, int count) in counts)
            {
                if (text.Length > 0)
                    text.Append(',');

                text.Append(id).Append(':').Append(count.ToString(CultureInfo.InvariantCulture));
            }

            return text.ToString();
        }
    }
}

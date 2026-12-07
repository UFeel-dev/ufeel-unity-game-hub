using System.Collections.Generic;
using System.Linq;

namespace GameHub.Survivor
{
    public sealed class SurvivorSpellStats
    {
        private readonly Dictionary<string, Entry> entries = new();

        public IEnumerable<(string SpellId, Entry Stats)> ByDamage =>
            entries.OrderByDescending(pair => pair.Value.Damage).ThenByDescending(pair => pair.Value.Casts).Select(pair => (pair.Key, pair.Value));

        public void Reset() => entries.Clear();

        public Entry? For(string spellId) => entries.GetValueOrDefault(spellId);

        public void RecordCast(string spellId) => Get(spellId).Casts++;

        public void RecordDamage(string spellId, int damage, bool killed)
        {
            Entry entry = Get(spellId);
            entry.Damage += damage;
            if (killed)
                entry.Kills++;
        }

        private Entry Get(string spellId)
        {
            if (!entries.TryGetValue(spellId, out Entry? entry))
            {
                entry = new Entry();
                entries.Add(spellId, entry);
            }

            return entry;
        }

        public sealed class Entry
        {
            public int Damage { get; set; }

            public int Kills { get; set; }

            public int Casts { get; set; }
        }
    }
}

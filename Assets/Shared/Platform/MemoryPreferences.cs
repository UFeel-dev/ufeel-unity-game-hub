using System.Collections.Generic;

namespace GameHub.Platform
{
    public sealed class MemoryPreferences : IPreferences
    {
        private readonly Dictionary<string, object> values = new();

        public bool Has(string key) => values.ContainsKey(key);

        public int GetInt(string key, int fallback) => values.TryGetValue(key, out object? value) && value is int number ? number : fallback;

        public long GetLong(string key, long fallback) => values.TryGetValue(key, out object? value) && value is long number ? number : fallback;

        public float GetFloat(string key, float fallback) => values.TryGetValue(key, out object? value) && value is float number ? number : fallback;

        public string GetString(string key, string fallback) => values.TryGetValue(key, out object? value) && value is string text ? text : fallback;

        public void SetInt(string key, int value) => values[key] = value;

        public void SetLong(string key, long value) => values[key] = value;

        public void SetFloat(string key, float value) => values[key] = value;

        public void SetString(string key, string value) => values[key] = value;

        public void Delete(string key) => values.Remove(key);

        public void Save()
        {
        }
    }
}

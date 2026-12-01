namespace GameHub.Platform
{
    public interface IPreferences
    {
        bool Has(string key);

        int GetInt(string key, int fallback);

        long GetLong(string key, long fallback);

        float GetFloat(string key, float fallback);

        string GetString(string key, string fallback);

        void SetInt(string key, int value);

        void SetLong(string key, long value);

        void SetFloat(string key, float value);

        void SetString(string key, string value);

        void Delete(string key);

        void Save();
    }
}

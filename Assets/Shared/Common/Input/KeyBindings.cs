using System;
using GameHub.Platform;

namespace GameHub.Common
{
    public sealed class KeyBindings
    {
        private const string Prefix = "GameHub.Keys.";

        private static readonly KeyAction[] Actions = (KeyAction[])Enum.GetValues(typeof(KeyAction));

        private readonly Func<KeyAction, int> defaultKey;
        private readonly Func<int, bool> canBind;
        private int[]? keys;

        public KeyBindings(Func<KeyAction, int> defaultKey, Func<int, bool> canBind)
        {
            this.defaultKey = defaultKey;
            this.canBind = canBind;
        }

        /// <summary>Gets a number that changes with the bindings.</summary>
        public int Version { get; private set; }

        public int Get(KeyAction action) => Load()[(int)action];

        /// <returns>The action that had the key, now bound to the previous key of this one.</returns>
        public KeyAction? Set(KeyAction action, int key)
        {
            int previous = Get(action);
            KeyAction? swapped = null;
            foreach (KeyAction other in Actions)
            {
                if (other != action && Get(other) == key)
                {
                    Store(other, previous);
                    swapped = other;
                }
            }

            Store(action, key);
            HubServices.Preferences.Save();
            return swapped;
        }

        public void Reset()
        {
            foreach (KeyAction action in Actions)
                HubServices.Preferences.Delete(Prefix + action);
            HubServices.Preferences.Save();
            Reload();
        }

        public void Reload()
        {
            keys = null;
            Version++;
        }

        private int[] Load()
        {
            if (keys != null)
                return keys;

            keys = new int[Actions.Length];
            foreach (KeyAction action in Actions)
            {
                int key = HubServices.Preferences.GetInt(Prefix + action, defaultKey(action));
                keys[(int)action] = canBind(key) ? key : defaultKey(action);
            }

            return keys;
        }

        private void Store(KeyAction action, int key)
        {
            Load()[(int)action] = key;
            HubServices.Preferences.SetInt(Prefix + action, key);
            Version++;
        }
    }
}

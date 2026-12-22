using System;
using System.Text;
using GameHub.Platform;

namespace GameHub.Common
{
    public static class PlayerNames
    {
        public const int MaxLength = 16;

        // ! no markup characters such as [ or <, the screens would read them as formatting
        private const string Punctuation = " -'._!?";

        public static string Of(uint player)
        {
            string name = Given(player);
            return name.Length > 0 ? name : Default(player);
        }

        public static string Default(uint player) => FormattableString.Invariant($"Player {player}");

        public static string Given(uint player) => Type(string.Empty, HubServices.UFeel.PlayerName(player) ?? string.Empty).Trim();

        public static string Type(string name, string typed)
        {
            StringBuilder text = new(name);
            foreach (char character in typed)
            {
                if (character == '\b')
                    text.Length = Math.Max(0, text.Length - 1);
                else if (text.Length < MaxLength && (char.IsLetterOrDigit(character) || Punctuation.Contains(character)))
                    text.Append(character);
            }

            return text.ToString();
        }
    }
}

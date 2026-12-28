using System;
using System.Collections.Generic;

namespace GameHub.Semaphore
{
    public sealed class SignalWords
    {
        public const int Longest = 7;

        private const int Remembered = 6;

        private readonly Random random;
        private readonly Queue<string> recent = new();

        public SignalWords(Random random)
        {
            this.random = random;
        }

        public static IReadOnlyList<string> All { get; } = new[]
        {
            "SEA", "BAY", "TUG", "NET", "KEY", "FAR", "MAP", "RAY", "JET", "CUT", "FUN",
            "MAST", "DECK", "SAND", "LAMP", "TUNA", "CRAB", "FLAG", "SALT", "RAFT", "KELP", "CLAM", "QUAY", "GULF", "SAFE", "CAPE", "SURF", "EAST", "LAND",
            "PEARL", "CABLE", "STERN", "CANAL", "PLANK", "BEARD", "STEAM", "BRAVE", "PLATE",
            "TANKER", "PLANET", "DANGER", "MARBLE", "LANTERN",
        };

        public string Next(int docked)
        {
            (int shortest, int longest) = docked switch
            {
                < 3 => (3, 3),
                < 7 => (3, 4),
                < 12 => (4, 5),
                _ => (4, Longest),
            };
            List<string> fitting = new();
            foreach (string word in All)
            {
                if (word.Length >= shortest && word.Length <= longest && !recent.Contains(word))
                    fitting.Add(word);
            }

            string next = fitting[random.Next(fitting.Count)];
            recent.Enqueue(next);
            if (recent.Count > Remembered)
                recent.Dequeue();

            return next;
        }
    }
}

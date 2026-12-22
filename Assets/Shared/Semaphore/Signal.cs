using System;
using System.Collections.Generic;

namespace GameHub.Semaphore
{
    /// <summary>The flag semaphore letters that need no crossed arm.</summary>
    public readonly struct Signal
    {
        public const float Tolerance = 30f;

        private const float Step = 45f;

        private static readonly Dictionary<char, Signal> Letters = new()
        {
            ['A'] = new(0, 1),
            ['B'] = new(0, 2),
            ['C'] = new(0, 3),
            ['D'] = new(0, 4),
            ['E'] = new(3, 0),
            ['F'] = new(2, 0),
            ['G'] = new(1, 0),
            ['J'] = new(2, 4),
            ['K'] = new(4, 1),
            ['L'] = new(3, 1),
            ['M'] = new(2, 1),
            ['N'] = new(1, 1),
            ['P'] = new(4, 2),
            ['Q'] = new(3, 2),
            ['R'] = new(2, 2),
            ['S'] = new(1, 2),
            ['T'] = new(4, 3),
            ['U'] = new(3, 3),
            ['V'] = new(1, 4),
            ['Y'] = new(2, 3),
        };

        private Signal(int left, int right)
        {
            Arms = new Arms(left * Step, right * Step);
        }

        public Arms Arms { get; }

        public static bool Has(char letter) => Letters.ContainsKey(letter);

        public static Signal Of(char letter) => Letters[letter];

        /// <summary>Tells which flags of the signal are held, whichever arm holds them.</summary>
        public (bool Left, bool Right) Held(Arms player)
        {
            float left = player.Left;
            float right = -player.Right;
            (bool Left, bool Right) straight = (IsNear(Arms.Left, left), IsNear(-Arms.Right, right));
            (bool Left, bool Right) swapped = (IsNear(Arms.Left, right), IsNear(-Arms.Right, left));
            return Count(swapped) > Count(straight) ? swapped : straight;
        }

        private static int Count((bool Left, bool Right) held) => (held.Left ? 1 : 0) + (held.Right ? 1 : 0);

        private static bool IsNear(float first, float second) => MathF.Abs(MathF.IEEERemainder(first - second, 360f)) <= Tolerance;
    }
}

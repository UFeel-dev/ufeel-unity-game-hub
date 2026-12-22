using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;
using UFeel;

namespace GameHub.Fireflies
{
    public sealed class PlayerHands
    {
        public const float GapSeconds = 0.25f;

        private const int MaxHands = 2;

        private readonly List<PlayerHand> hands = new();
        private readonly Dictionary<int, Seen> seen = new();
        private readonly List<int> gone = new();

        public IReadOnlyList<PlayerHand> Read(HandTrackingResult result, Vector2 size, float deltaTime)
        {
            hands.Clear();
            gone.Clear();
            foreach (Hand hand in result.Hands)
            {
                if (!seen.TryGetValue(hand.Id, out Seen? known))
                    seen[hand.Id] = known = new Seen();
                known.AwayTime = 0f;
                known.Last = PlayerHand.From(hand, size, known.Glide, deltaTime);
                hands.Add(known.Last);
            }

            foreach ((int id, Seen known) in seen)
            {
                if (result.Find(id) != null)
                    continue;

                known.AwayTime += deltaTime;
                if (known.AwayTime >= GapSeconds || hands.Count >= MaxHands)
                    gone.Add(id);
                else
                    hands.Add(known.Last);
            }

            foreach (int id in gone)
                seen.Remove(id);
            return hands;
        }

        private sealed class Seen
        {
            public Glide Glide { get; } = new(Glide.PointerSeconds);

            public PlayerHand Last { get; set; }

            public float AwayTime { get; set; }
        }
    }
}

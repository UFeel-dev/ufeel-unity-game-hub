using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;
using UFeel;

namespace GameHub.Fireflies
{
    public sealed class PlayerHands
    {
        public const float GapSeconds = 0.4f;

        private const int MaxHands = 2;
        private const float CoastSeconds = 0.08f;
        private const float SameHandReach = 0.35f;

        private readonly List<PlayerHand> hands = new();
        private readonly List<Seen> seen = new();

        public IReadOnlyList<PlayerHand> Read(HandTrackingResult result, Vector2 size, float deltaTime)
        {
            hands.Clear();
            foreach (Hand hand in result.Hands)
            {
                Seen known = seen.Find(candidate => candidate.Hand.Id == hand.Id) ?? Lost(hand, result) ?? Add(hand);
                known.AwayTime = 0f;
                known.SampleAge = ReferenceEquals(known.Hand, hand) ? known.SampleAge + deltaTime : 0f;
                known.Hand = hand;
                hands.Add(known.Follow(size, deltaTime));
            }

            for (int i = seen.Count - 1; i >= 0; i--)
            {
                Seen known = seen[i];
                if (result.Find(known.Hand.Id) != null)
                    continue;

                known.AwayTime += deltaTime;
                known.SampleAge += deltaTime;
                if (known.AwayTime >= GapSeconds || hands.Count >= MaxHands)
                    seen.RemoveAt(i);
                else
                    hands.Add(known.Follow(size, deltaTime));
            }

            return hands;
        }

        // * a fast hand is lost in the motion blur and can come back as a new one
        private Seen? Lost(Hand hand, HandTrackingResult result)
        {
            Seen? nearest = null;
            float best = float.MaxValue;
            foreach (Seen known in seen)
            {
                float distance = Vector2.Distance(Pointer(known.Hand), Pointer(hand));
                if (distance >= best || result.Find(known.Hand.Id) != null || (known.Hand.Handedness != hand.Handedness && distance > SameHandReach))
                    continue;

                nearest = known;
                best = distance;
            }

            return nearest;
        }

        private Seen Add(Hand hand)
        {
            Seen added = new(hand);
            seen.Add(added);
            return added;
        }

        private static Vector2 Pointer(Hand hand) => new(hand.PointerX, hand.PointerY);

        private sealed class Seen
        {
            private readonly Glide glide = new(Glide.PointerSeconds);
            private readonly int id;

            public Seen(Hand hand)
            {
                id = hand.Id;
                Hand = hand;
            }

            public Hand Hand { get; set; }

            public float AwayTime { get; set; }

            public float SampleAge { get; set; }

            public PlayerHand Follow(Vector2 size, float deltaTime)
            {
                Vector2 pointer = Pointer(Hand);
                float coast = CoastSeconds * (1f - MathF.Exp(-SampleAge / CoastSeconds));
                Vector2 ahead = Vector2.Clamp(pointer + (new Vector2(Hand.VelocityX, Hand.VelocityY) * coast), Vector2.Zero, Vector2.One);
                return PlayerHand.From(id, Hand, glide.Follow(ahead * size, deltaTime), pointer * size);
            }
        }
    }
}

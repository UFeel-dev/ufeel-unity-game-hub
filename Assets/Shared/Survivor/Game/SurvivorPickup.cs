using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public enum SurvivorPickupKind
    {
        Heart,
        Magnet,
        Bomb,
        Chest,
    }

    public sealed class SurvivorPickup : SurvivorEntity
    {
        private const float CollectionDistance = 40f;
        private const float Lifetime = 20f;
        private const float BlinkTime = 3f;
        private const float BobHeight = 5f;

        private static readonly Rgba HeartColor = new(1f, 0.3f, 0.38f);
        private static readonly Rgba MagnetColor = new(0.95f, 0.25f, 0.25f);
        private static readonly Rgba MagnetTipColor = new(0.85f, 0.88f, 0.92f);
        private static readonly Rgba BombColor = new(0.16f, 0.16f, 0.2f);
        private static readonly Rgba FuseColor = new(1f, 0.75f, 0.2f);
        private static readonly Rgba GlowColor = new(1f, 1f, 1f, 0.18f);
        private static readonly Rgba ChestColor = new(0.55f, 0.32f, 0.15f);
        private static readonly Rgba ChestTrimColor = new(1f, 0.82f, 0.3f);

        private SurvivorGameManager manager = null!;
        private SurvivorPlayerController player = null!;
        private SurvivorPickupKind kind;
        private float elapsed;

        public static void Spawn(SurvivorWorld world, Vector2 position, SurvivorPickupKind kind)
        {
            world.Add(new SurvivorPickup { kind = kind, Layer = 5, IsRunEntity = true, Position = position });
        }

        protected override void OnAdded()
        {
            manager = World.Game;
            player = World.Player;
        }

        public override void Tick(float delta)
        {
            elapsed += delta;
            if (elapsed >= Lifetime)
            {
                Remove();
                return;
            }

            Visible = elapsed < Lifetime - BlinkTime || SurvivorMath.PosMod(elapsed, 0.25f) < 0.15f;
            if (Position.DistanceSquaredTo(player.Position) <= CollectionDistance * CollectionDistance)
            {
                manager.CollectPickup(kind, Position);
                Remove();
                return;
            }
        }

        public override void Draw(ISurvivorCanvas canvas)
        {
            Vector2 center = new(0f, MathF.Sin(elapsed * 4f) * BobHeight);
            canvas.Circle(center, 20f, GlowColor);
            switch (kind)
            {
                case SurvivorPickupKind.Heart:
                    canvas.Circle(center + new Vector2(-5f, -3f), 6.5f, HeartColor);
                    canvas.Circle(center + new Vector2(5f, -3f), 6.5f, HeartColor);
                    canvas.Polygon(
                        new[] { center + new Vector2(-11.5f, -1f), center + new Vector2(11.5f, -1f), center + new Vector2(0f, 12f) },
                        HeartColor);
                    break;
                case SurvivorPickupKind.Magnet:
                    canvas.Arc(center + new Vector2(0f, -2f), 9f, 0f, SurvivorMath.Pi, 16, MagnetColor, 6f, true);
                    canvas.Line(center + new Vector2(-9f, -2f), center + new Vector2(-9f, -10f), MagnetColor, 6f);
                    canvas.Line(center + new Vector2(9f, -2f), center + new Vector2(9f, -10f), MagnetColor, 6f);
                    canvas.Rect(new SurvivorRect(center + new Vector2(-12f, -14f), new Vector2(6f, 5f)), MagnetTipColor);
                    canvas.Rect(new SurvivorRect(center + new Vector2(6f, -14f), new Vector2(6f, 5f)), MagnetTipColor);
                    break;
                case SurvivorPickupKind.Chest:
                    canvas.Circle(center, 26f, new Rgba(ChestTrimColor, 0.25f + (0.15f * MathF.Sin(elapsed * 5f))));
                    canvas.Rect(new SurvivorRect(center + new Vector2(-14f, -8f), new Vector2(28f, 18f)), ChestColor);
                    canvas.Rect(new SurvivorRect(center + new Vector2(-14f, -12f), new Vector2(28f, 6f)), ChestTrimColor);
                    canvas.Rect(new SurvivorRect(center + new Vector2(-3f, -4f), new Vector2(6f, 7f)), ChestTrimColor);
                    break;
                default:
                    canvas.Circle(center + new Vector2(0f, 2f), 10f, BombColor);
                    canvas.Line(center + new Vector2(4f, -6f), center + new Vector2(9f, -13f), FuseColor, 2f);
                    canvas.Circle(center + new Vector2(9f, -13f), 2.5f + (Math.Abs(MathF.Sin(elapsed * 12f)) * 1.5f), FuseColor);
                    break;
            }
        }
    }
}

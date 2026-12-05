using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorArenaChunk
    {
        private const float GridSpacing = 128f;
        private const float EdgeMargin = 40f;

        private readonly SurvivorRect bounds;
        private readonly int seed;
        private readonly int decorations;
        private readonly float clearRadius;

        public SurvivorArenaChunk(SurvivorRect area, int decorationSeed, int decorationCount, float sanctuaryRadius)
        {
            bounds = area;
            seed = decorationSeed;
            decorations = decorationCount;
            clearRadius = sanctuaryRadius;
        }

        public SurvivorRect Bounds => bounds;

        public void Draw(ISurvivorCanvas canvas, SurvivorArenaTheme theme)
        {
            DrawGrid(canvas, theme);
            DrawDecorations(canvas, theme);
        }

        private void DrawGrid(ISurvivorCanvas canvas, SurvivorArenaTheme theme)
        {
            const float extent = SurvivorArena.WorldExtent;
            float firstX = -extent + (MathF.Ceiling((bounds.Position.X + extent) / GridSpacing) * GridSpacing);
            float firstY = -extent + (MathF.Ceiling((bounds.Position.Y + extent) / GridSpacing) * GridSpacing);
            for (float x = firstX; x < bounds.End.X; x += GridSpacing)
                canvas.Line(new Vector2(x, bounds.Position.Y), new Vector2(x, bounds.End.Y), theme.Grid, 1f);

            for (float y = firstY; y < bounds.End.Y; y += GridSpacing)
                canvas.Line(new Vector2(bounds.Position.X, y), new Vector2(bounds.End.X, y), theme.Grid, 1f);
        }

        private void DrawDecorations(ISurvivorCanvas canvas, SurvivorArenaTheme theme)
        {
            SurvivorRandom random = new(seed);
            const float limit = SurvivorArena.WorldExtent - EdgeMargin;
            for (int i = 0; i < decorations; i++)
            {
                Vector2 position = bounds.Position + new Vector2(random.Value() * bounds.Size.X, random.Value() * bounds.Size.Y);
                if (position.LengthSquared() < clearRadius * clearRadius || Math.Abs(position.X) > limit || Math.Abs(position.Y) > limit)
                    continue;

                switch (theme.Pick(random.Value()))
                {
                    case SurvivorDecoration.Tuft:
                        DrawGrassTuft(canvas, theme, position, random);
                        break;
                    case SurvivorDecoration.Flower:
                        DrawFlower(canvas, theme, position, theme.Petals.Count == 0 ? theme.FlowerCenter : theme.Petals[random.Range(0, theme.Petals.Count - 1)]);
                        break;
                    case SurvivorDecoration.Pebble:
                        canvas.Circle(position, random.Range(3f, 7f), theme.Pebble);
                        break;
                    case SurvivorDecoration.Crack:
                        DrawCrack(canvas, theme, position, random);
                        break;
                    case SurvivorDecoration.Ember:
                        canvas.Circle(position, random.Range(4f, 7f), new Rgba(theme.Ember, theme.Ember.A * 0.3f));
                        canvas.Circle(position, random.Range(1.5f, 2.5f), theme.Ember);
                        break;
                    default:
                        DrawBone(canvas, theme, position, random);
                        break;
                }
            }
        }

        private static void DrawGrassTuft(ISurvivorCanvas canvas, SurvivorArenaTheme theme, Vector2 position, SurvivorRandom random)
        {
            for (int blade = -1; blade <= 1; blade++)
            {
                Vector2 tip = position + new Vector2((blade * 5f) + random.Range(-2f, 2f), -random.Range(8f, 14f));
                canvas.Line(position + new Vector2(blade * 2f, 0f), tip, theme.Tuft, 2f);
            }
        }

        private static void DrawFlower(ISurvivorCanvas canvas, SurvivorArenaTheme theme, Vector2 position, Rgba petals)
        {
            for (int petal = 0; petal < 5; petal++)
                canvas.Circle(position + (SurvivorMath.FromAngle(petal * SurvivorMath.Tau / 5f) * 4f), 3f, petals);

            canvas.Circle(position, 2.2f, theme.FlowerCenter);
        }

        private static void DrawCrack(ISurvivorCanvas canvas, SurvivorArenaTheme theme, Vector2 position, SurvivorRandom random)
        {
            Vector2 point = position;
            float angle = random.Range(0f, SurvivorMath.Tau);
            for (int segment = 0; segment < 4; segment++)
            {
                angle += random.Range(-0.7f, 0.7f);
                Vector2 next = point + (SurvivorMath.FromAngle(angle) * random.Range(8f, 16f));
                canvas.Line(point, next, theme.Crack, 2f);
                point = next;
            }
        }

        private static void DrawBone(ISurvivorCanvas canvas, SurvivorArenaTheme theme, Vector2 position, SurvivorRandom random)
        {
            Vector2 axis = SurvivorMath.FromAngle(random.Range(0f, SurvivorMath.Tau)) * 7f;
            canvas.Line(position - axis, position + axis, theme.Bone, 2.5f);
            canvas.Circle(position - axis, 2.5f, theme.Bone);
            canvas.Circle(position + axis, 2.5f, theme.Bone);
        }
    }
}

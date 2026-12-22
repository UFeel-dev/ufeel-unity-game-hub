using System.Numerics;
using GameHub.Common;

namespace GameHub.Shared.Tests;

public sealed class GlideTests
{
    [Fact]
    public void SpreadsCameraStepsOverTheFrames()
    {
        const float speed = 600f;
        Glide glide = new(Glide.PointerSeconds);
        List<float> steps = new();
        float last = 0f;
        for (int frame = 0; frame < 120; frame++)
        {
            float seen = speed * (frame / 4) * 4f / 120f;
            float shown = glide.Follow(new Vector2(seen, 0f), 1f / 120f).X;
            if (frame > 40)
                steps.Add(shown - last);
            last = shown;
        }

        Assert.All(steps, step => Assert.InRange(step, 0.6f * speed / 120f, 1.4f * speed / 120f));
    }

    [Fact]
    public void ArrivesWithoutOvershooting()
    {
        Glide glide = new(Glide.PointerSeconds);
        glide.Follow(Vector2.Zero, 0f);
        for (int frame = 0; frame < 30; frame++)
            Assert.InRange(glide.Follow(new Vector2(100f, 0f), 1f / 60f).X, 0f, 100f);

        Assert.Equal(100f, glide.Position.X, 1f);
    }

    [Fact]
    public void StartsWhereItIsFirstSeen()
    {
        Glide glide = new(Glide.PointerSeconds);
        Assert.Equal(new Vector2(5f, 6f), glide.Follow(new Vector2(5f, 6f), 0.1f));

        glide.Reset();
        Assert.Equal(new Vector2(50f, 60f), glide.Follow(new Vector2(50f, 60f), 0.1f));
    }
}

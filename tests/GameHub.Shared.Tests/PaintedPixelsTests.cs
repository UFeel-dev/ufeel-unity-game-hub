using System.Numerics;
using GameHub.Common;
using GameHub.Maze;

namespace GameHub.Shared.Tests;

public sealed class PaintedPixelsTests
{
    private static readonly UiAtlas Atlas = new();

    public static TheoryData<UiIcon> Icons
    {
        get
        {
            TheoryData<UiIcon> icons = new();
            foreach (UiIcon icon in Enum.GetValues<UiIcon>().Where(icon => UiAtlas.AreaOf(icon) != null))
                icons.Add(icon);
            return icons;
        }
    }

    [Theory]
    [MemberData(nameof(Icons))]
    public void EveryIconIsPaintedInsideItsArea(UiIcon icon)
    {
        UiAtlasArea area = UiAtlas.AreaOf(icon)!.Value;
        byte[] pixels = Pixels(area).ToArray();
        Assert.InRange(pixels.Average(pixel => pixel / 255f), 0.03f, 0.9f);
        Assert.InRange(area.X + area.Width, 1, UiAtlas.Size);
        Assert.InRange(area.Y + area.Height, 1, UiAtlas.Size);
    }

    [Fact]
    public void NoTwoIconsShareAPixel()
    {
        UiAtlasArea[] areas = Enum.GetValues<UiIcon>().Select(UiAtlas.AreaOf).OfType<UiAtlasArea>().Append(UiAtlas.Solid).ToArray();
        for (int i = 0; i < areas.Length; i++)
        {
            for (int j = 0; j < i; j++)
                Assert.False(Overlap(areas[i], areas[j]), $"{i} and {j}");
        }
    }

    [Fact]
    public void TheSolidAreaIsOpaque()
    {
        Assert.All(Pixels(UiAtlas.Solid), pixel => Assert.Equal(255, pixel));
        Assert.Null(UiAtlas.AreaOf(UiIcon.None));
    }

    [Fact]
    public void SoftIconsFadeFromTheirCenter()
    {
        Assert.Equal(255, At(UiIcon.Circle, 0.5f, 0.5f));
        Assert.Equal(0, At(UiIcon.Circle, 0.02f, 0.02f));
        Assert.Equal(0, At(UiIcon.Ring, 0.5f, 0.5f));
        Assert.Equal(255, At(UiIcon.Ring, 0.95f, 0.5f));
        Assert.True(At(UiIcon.Glow, 0.5f, 0.5f) > At(UiIcon.Glow, 0.7f, 0.5f));
        Assert.True(At(UiIcon.Vignette, 0.5f, 0.5f) < At(UiIcon.Vignette, 0.02f, 0.02f));
        Assert.True(At(UiIcon.Fade, 0.5f, 0.1f) > At(UiIcon.Fade, 0.5f, 0.9f));
        Assert.Equal(255, At(UiIcon.Arrow, 0.5f, 0.6f));
        Assert.Equal(0, At(UiIcon.ArrowOutline, 0.5f, 0.6f));
    }

    [Theory]
    [InlineData(UiIcon.Heart, 0.5f, 0.5f, 0.5f, 0.98f)]
    [InlineData(UiIcon.Play, 0.45f, 0.5f, 0.95f, 0.95f)]
    [InlineData(UiIcon.Hexagon, 0.5f, 0.5f, 0.02f, 0.02f)]
    [InlineData(UiIcon.Lock, 0.5f, 0.2f, 0.02f, 0.95f)]
    [InlineData(UiIcon.Reset, 0.5f, 0.18f, 0.5f, 0.5f)]
    [InlineData(UiIcon.Checked, 0.45f, 0.35f, 0.5f, 0.99f)]
    public void DrawnIconsAreFilledWhereTheyShouldBe(UiIcon icon, float u, float v, float emptyU, float emptyV)
    {
        Assert.InRange(At(icon, u, v), 128, 255);
        Assert.InRange(At(icon, emptyU, emptyV), 0, 127);
    }

    [Fact]
    public void DistancesAreNegativeInsideAShape()
    {
        Vector2[] square = { new(-1f, -1f), new(1f, -1f), new(1f, 1f), new(-1f, 1f) };
        Assert.Equal(-1f, ShapeDistance.Polygon(Vector2.Zero, square), 4);
        Assert.Equal(1f, ShapeDistance.Polygon(new Vector2(2f, 0.2f), square), 4);
        Assert.Equal(-2f, ShapeDistance.Circle(Vector2.Zero, 2f));
        Assert.Equal(-0.1f, ShapeDistance.Ring(new Vector2(0f, 1f), 1f, 0.1f), 4);
        Assert.Equal(1f, ShapeDistance.Segment(new Vector2(3f, 0f), Vector2.Zero, new Vector2(2f, 0f)), 4);
        Assert.Equal(-1f, ShapeDistance.Box(Vector2.Zero, Vector2.Zero, new Vector2(2f, 1f), 0.1f), 4);
        Assert.Equal(1f, ShapeDistance.Box(new Vector2(3f, 0f), Vector2.Zero, new Vector2(2f, 1f), 0.1f), 4);
    }

    [Fact]
    public void AnImageIsPaintedRowByRow()
    {
        PixelImage image = new(3, 2, (x, y) => new Rgba(x, y, 0f));
        Assert.Equal((3, 2, 6), (image.Width, image.Height, image.Pixels.Count));
        Assert.Equal(new Rgba(2f, 1f, 0f), image[2, 1]);
        Assert.Equal(image[1, 0], image.Pixels[1]);
    }

    [Fact]
    public void MazeSurfacesAreOpaqueAndNeverFlat()
    {
        foreach (PixelImage surface in new[] { MazeSurfaces.Floor(), MazeSurfaces.Wall(), MazeSurfaces.Ceiling() })
        {
            Assert.All(surface.Pixels, pixel => Assert.Equal(1f, pixel.A));
            Assert.All(surface.Pixels, pixel => Assert.InRange(pixel.R, 0f, 1f));
            Assert.True(surface.Pixels.Distinct().Count() > 5);
        }
    }

    [Fact]
    public void EveryMarkedRoomHasItsOwnIcon()
    {
        RoomKind[] marked = Enum.GetValues<RoomKind>().Where(kind => MazeIconImages.Of(kind) != null).ToArray();
        Assert.Equal(new[] { RoomKind.Start, RoomKind.Exit, RoomKind.Hint, RoomKind.Trap, RoomKind.Bonus }.Order(), marked.Order());
        PixelImage[] images = marked.Select(kind => MazeIconImages.Of(kind)!).Append(MazeIconImages.TriangleRoom()).ToArray();
        for (int i = 0; i < images.Length; i++)
        {
            Assert.Contains(images[i].Pixels, pixel => pixel.A > 0.99f);
            Assert.Contains(images[i].Pixels, pixel => pixel.A == 0f);
            for (int j = 0; j < i; j++)
                Assert.False(images[i].Pixels.SequenceEqual(images[j].Pixels));
        }
    }

    [Fact]
    public void ThePlayerArrowHasADarkRimAndItsViewFadesForward()
    {
        PixelImage player = MazeIconImages.Player();
        Assert.Equal(Rgba.White, player[64, 76]);
        Assert.Contains(player.Pixels, pixel => pixel.A > 0.9f && pixel.R < 0.1f);

        PixelImage view = MazeIconImages.ViewCone();
        Assert.True(view[64, 80].A > view[64, 110].A);
        Assert.Equal(0f, view[64, 40].A);
    }

    private static byte At(UiIcon icon, float u, float v)
    {
        UiAtlasArea area = UiAtlas.AreaOf(icon)!.Value;
        return Atlas.Opacity[((area.Y + (int)(v * area.Height)) * UiAtlas.Size) + area.X + (int)(u * area.Width)];
    }

    private static IEnumerable<byte> Pixels(UiAtlasArea area) =>
        Enumerable.Range(0, area.Width * area.Height).Select(i => Atlas.Opacity[((area.Y + (i / area.Width)) * UiAtlas.Size) + area.X + (i % area.Width)]);

    private static bool Overlap(UiAtlasArea a, UiAtlasArea b) =>
        a.X < b.X + b.Width && b.X < a.X + a.Width && a.Y < b.Y + b.Height && b.Y < a.Y + a.Height;
}

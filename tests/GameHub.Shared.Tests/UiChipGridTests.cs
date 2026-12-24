using System.Numerics;
using GameHub.Common;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class UiChipGridTests
{
    private readonly FakeServices services = new();
    private readonly FakeUiLayer layer = new();

    [Fact]
    public void ArrowsMoveBetweenTheRowsOfEverySection()
    {
        IUiChipGrid grid = Grid(400f, ("Fire", 5), ("Ice", 2));
        grid.HasFocus = true;

        Assert.Equal(1, Press(grid, MenuKey.Right).Row);
        Assert.Equal(2, Press(grid, MenuKey.Right).Row);
        Assert.Equal(4, Press(grid, MenuKey.Down).Row);
        Assert.Equal(6, Press(grid, MenuKey.Down).Row);
        Assert.Equal(TableAction.None, Press(grid, MenuKey.Down).Action);
        Assert.Equal(TableAction.None, Press(grid, MenuKey.Right).Action);
        Assert.Equal(5, Press(grid, MenuKey.Left).Row);
        Assert.Equal(3, Press(grid, MenuKey.Up).Row);
        Assert.Equal(0, Press(grid, MenuKey.Up).Row);
        Assert.Equal(TableAction.ExitUp, Press(grid, MenuKey.Up).Action);
        Assert.Equal(TableAction.None, Press(grid, MenuKey.Left).Action);
    }

    [Fact]
    public void AnEmptySectionIsSteppedOver()
    {
        IUiChipGrid grid = Grid(400f, ("Fire", 2), ("Nothing", 0), ("Ice", 2));
        grid.HasFocus = true;
        Assert.Equal(2, Press(grid, MenuKey.Down).Row);
        Assert.Equal(0, Press(grid, MenuKey.Up).Row);
    }

    [Fact]
    public void AHeldArrowRepeats()
    {
        IUiChipGrid grid = Grid(400f, ("Fire", 9));
        grid.HasFocus = true;
        services.Keys.Down.Add(MenuKey.Right);
        grid.HandleInput(0.1f, layer.Pointer);
        grid.HandleInput(0.1f, layer.Pointer);
        Assert.Equal(1, grid.Selected);
        grid.HandleInput(0.3f, layer.Pointer);
        grid.HandleInput(0.09f, layer.Pointer);
        Assert.Equal(3, grid.Selected);
    }

    [Fact]
    public void ThePointerPicksAChip()
    {
        IUiChipGrid grid = Grid(400f, ("Fire", 5));
        layer.PointAt(layer.Labelled("Fire 4"));
        TableEvent hover = grid.HandleInput(0.1f, layer.Pointer);
        Assert.Equal((TableAction.Moved, 4), (hover.Action, hover.Row));
        Assert.True(grid.HasFocus);

        layer.Pointer.Moved = false;
        layer.Pointer.Pressed = true;
        TableEvent click = grid.HandleInput(0.1f, layer.Pointer);
        Assert.Equal((TableAction.Confirmed, 4, true), (click.Action, click.Row, click.FromPointer));
    }

    [Fact]
    public void KeysNeedTheFocus()
    {
        IUiChipGrid grid = Grid(400f, ("Fire", 5));
        Assert.Equal(TableAction.None, Press(grid, MenuKey.Confirm).Action);
        grid.HasFocus = true;
        Assert.Equal(TableAction.Confirmed, Press(grid, MenuKey.Confirm).Action);
        Assert.Equal(TableAction.Confirmed, Press(grid, MenuKey.Space).Action);
    }

    [Fact]
    public void TheGridScrollsToTheSelectedChip()
    {
        IUiChipGrid grid = Grid(120f, ("Fire", 24));
        FakeUiNode content = layer.Nodes[1];
        grid.HasFocus = true;
        for (int i = 0; i < 7; i++)
            Press(grid, MenuKey.Down);
        Assert.True(content.Rect.Y < 0f);
        for (int i = 0; i < 7; i++)
            Press(grid, MenuKey.Up);
        Assert.Equal(0f, content.Rect.Y);

        layer.PointAt(layer.Nodes[0]);
        layer.Pointer.Scroll = -1f;
        grid.HandleInput(0.1f, layer.Pointer);
        Assert.Equal(-60f, content.Rect.Y);
        layer.Pointer.Scroll = 1f;
        grid.HandleInput(0.1f, layer.Pointer);
        Assert.Equal(0f, content.Rect.Y);
    }

    [Fact]
    public void TheMarkedChipStaysLit()
    {
        IUiChipGrid grid = Grid(400f, ("Fire", 3));
        grid.Marked = 2;
        grid.Paint();
        grid.Tick(0.1f);
        Assert.Equal(UiPalette.Text, layer.Labelled("Fire 2").Color);
        Assert.NotEqual(UiPalette.Text, layer.Labelled("Fire 1").Color);
    }

    [Fact]
    public void AnEmptyGridIgnoresInput()
    {
        IUiChipGrid grid = Grid(400f);
        grid.HasFocus = true;
        Assert.Equal(0, grid.Count);
        Assert.Equal(TableAction.None, Press(grid, MenuKey.Confirm).Action);
    }

    [Fact]
    public void TheGridActsAsOneNode()
    {
        IUiChipGrid grid = Grid(400f, ("Fire", 3));
        grid.Rect = new UiRect(1f, 2f, 3f, 4f);
        grid.Alpha = 0.5f;
        grid.Scale = 2f;
        grid.Visible = false;
        Assert.Equal((new UiRect(1f, 2f, 3f, 4f), 0.5f, 2f, false), (grid.Rect, grid.Alpha, grid.Scale, grid.Visible));
        grid.Remove();
        Assert.True(layer.Nodes[0].Removed);
    }

    private IUiChipGrid Grid(float height, params (string Title, int Count)[] sections)
    {
        ChipSection[] chips = sections.Select(section => new ChipSection(section.Title, Enumerable.Range(0, section.Count).Select(i => $"{section.Title} {i}").ToArray())).ToArray();
        return layer.ChipGrid(new UiRect(20f, 30f, 300f, height), chips, 3);
    }

    private TableEvent Press(IUiChipGrid grid, MenuKey key)
    {
        services.Clock.Frame++;
        services.Keys.Down.Add(key);
        TableEvent result = grid.HandleInput(0.01f, layer.Pointer);
        services.Keys.Down.Remove(key);
        grid.HandleInput(0.01f, layer.Pointer);
        return result;
    }
}

using System.Numerics;
using GameHub.Common;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class UiTableTests
{
    private const float RowHeight = 50f;

    private readonly FakeServices services = new();
    private readonly FakeUiLayer layer = new();

    public UiTableTests() => UiSkin.Current = UiSkin.Default;

    [Fact]
    public void ArrowsMoveTheSelectionAndWrapAround()
    {
        UiTable table = Table(3);

        Assert.Equal(TableAction.Moved, Press(table, MenuKey.Down).Action);
        Assert.Equal(1, table.Selected);
        Press(table, MenuKey.Up);
        Press(table, MenuKey.Up);
        Assert.Equal(2, table.Selected);
        Press(table, MenuKey.Down);
        Assert.Equal(0, table.Selected);
        Assert.Equal(4, services.Sounds.Played.Count(cue => cue == SoundCue.MenuMove));
    }

    [Fact]
    public void AHeldArrowWaitsThenRepeats()
    {
        UiTable table = Table(20);
        services.Keys.Down.Add(MenuKey.Down);
        table.HandleInput(0.1f, layer.Pointer);
        table.HandleInput(0.1f, layer.Pointer);
        Assert.Equal(1, table.Selected);

        table.HandleInput(0.3f, layer.Pointer);
        table.HandleInput(0.08f, layer.Pointer);
        Assert.Equal(3, table.Selected);
    }

    [Fact]
    public void ATableThatDoesNotWrapReportsItsEnds()
    {
        UiTable table = Table(2);
        table.Wraps = false;

        Assert.Equal(TableAction.ExitUp, Press(table, MenuKey.Up).Action);
        Press(table, MenuKey.Down);
        Assert.Equal(TableAction.ExitDown, Press(table, MenuKey.Down).Action);
        Assert.Equal(1, table.Selected);
    }

    [Fact]
    public void ASingleRowStaysSelected()
    {
        UiTable table = Table(1);
        Assert.Equal(TableAction.None, Press(table, MenuKey.Down).Action);
    }

    [Fact]
    public void KeysConfirmAdjustAndGoBack()
    {
        UiTable table = Table(3);
        table.SelectRow(1);

        Assert.Equal((TableAction.Confirmed, 1), Read(Press(table, MenuKey.Confirm)));
        Assert.Equal((TableAction.Confirmed, 1), Read(Press(table, MenuKey.Space)));
        Assert.Equal((TableAction.Decrease, 1), Read(Press(table, MenuKey.Left)));
        Assert.Equal((TableAction.Increase, 1), Read(Press(table, MenuKey.Right)));
        Assert.Equal((TableAction.Back, 1), Read(Press(table, MenuKey.Back)));
        Assert.Contains(SoundCue.MenuBack, services.Sounds.Played);

        table.AllowBack = false;
        Assert.Equal(TableAction.None, Press(table, MenuKey.Back).Action);
    }

    [Fact]
    public void ASilentTablePlaysNothing()
    {
        UiTable table = Table(3);
        table.PlaysSounds = false;
        Press(table, MenuKey.Down);
        Assert.Empty(services.Sounds.Played);
    }

    [Fact]
    public void WithoutFocusOnlyThePointerActs()
    {
        UiTable table = Table(3);
        table.HasFocus = false;
        Assert.Equal(TableAction.None, Press(table, MenuKey.Confirm).Action);

        PointAtRow(1);
        Assert.Equal((TableAction.Moved, 1), Read(table.HandleInput(0.1f, layer.Pointer)));
        Assert.True(table.HasFocus);

        layer.Pointer.Moved = false;
        layer.Pointer.Pressed = true;
        TableEvent click = table.HandleInput(0.1f, layer.Pointer);
        Assert.Equal((TableAction.Confirmed, 1), Read(click));
        Assert.True(click.FromPointer);
    }

    [Fact]
    public void ALongTableScrollsWithTheWheelAndTheSelection()
    {
        UiTable table = Table(10, visible: 4);
        FakeUiNode track = layer.Nodes[^2];
        FakeUiNode thumb = layer.Nodes[^1];
        Assert.True(track.Visible);
        Assert.Equal(0f, thumb.Rect.Y);

        PointAtRow(0);
        layer.Pointer.Moved = false;
        layer.Pointer.Scroll = -1f;
        table.HandleInput(0.1f, layer.Pointer);
        Assert.Equal(1, table.Selected);
        Assert.Contains("Row 4", layer.VisibleTexts);
        Assert.DoesNotContain("Row 0", layer.VisibleTexts);

        layer.Pointer.Scroll = 1f;
        table.HandleInput(0.1f, layer.Pointer);
        Assert.Contains("Row 0", layer.VisibleTexts);

        layer.Pointer.Scroll = 0f;
        table.SelectRow(99);
        Assert.Equal(9, table.Selected);
        Assert.Contains("Row 9", layer.VisibleTexts);
        Assert.Equal(track.Rect.Height, thumb.Rect.Y + thumb.Rect.Height, 3);

        table.SelectRow(0);
        Assert.Contains("Row 0", layer.VisibleTexts);
    }

    [Fact]
    public void AReadOnlyTableOnlyScrolls()
    {
        UiTable table = Table(10, visible: 4);
        table.Interactive = false;
        Assert.Equal(TableAction.None, Press(table, MenuKey.Confirm).Action);

        PointAtRow(0);
        layer.Pointer.Scroll = -1f;
        table.HandleInput(0.1f, layer.Pointer);
        Assert.DoesNotContain("Row 0", layer.VisibleTexts);
        layer.Pointer.Scroll = 1f;
        table.HandleInput(0.1f, layer.Pointer);
        Assert.Contains("Row 0", layer.VisibleTexts);
    }

    [Fact]
    public void AnEmptyTableIgnoresInput()
    {
        UiTable table = Table(0);
        table.SelectRow(3);
        Assert.Equal(0, table.Selected);
        Assert.Equal(0, table.Count);
        Assert.Equal(TableAction.None, Press(table, MenuKey.Confirm).Action);
        Assert.False(layer.Nodes[^2].Visible);
    }

    [Fact]
    public void ButtonsInACellReportWhichOneWasClicked()
    {
        UiTable table = new(layer, new UiRect(100f, 100f, 900f, 200f), Columns(TextAlign.Left, TextAlign.Right), RowHeight);
        table.SetRows(new[] { new TableRow(new[] { TableCell.Plain("Fireball"), TableCell.Buttons(new[] { "One", "Two" }, 1, new[] { true }) }) }, 0);

        TableEvent click = Click(table, layer.Labelled("Two"));
        Assert.Equal((TableAction.Button, 0, 1, 1), (click.Action, click.Row, click.Column, click.Button));

        TableEvent disabled = Click(table, layer.Labelled("One"));
        Assert.Equal((TableAction.Confirmed, -1), (disabled.Action, disabled.Column));
    }

    [Fact]
    public void SteppersAndSwitchesTurnClicksIntoChanges()
    {
        UiTable table = new(layer, new UiRect(0f, 0f, 900f, 200f), Columns(TextAlign.Center, TextAlign.TopRight), RowHeight);
        table.SetRows(new[] { new TableRow(new[] { TableCell.Stepper("50%"), TableCell.Switch(true, "On") }) }, 0);

        Assert.Equal(TableAction.Decrease, Click(table, layer.Labelled("-")).Action);
        Assert.Equal(TableAction.Increase, Click(table, layer.Labelled("+")).Action);

        FakeUiNode knob = layer.Nodes[^1];
        TableEvent toggle = Click(table, knob.Parent!);
        Assert.Equal((TableAction.Confirmed, 1, 0), (toggle.Action, toggle.Column, toggle.Button));

        float on = knob.Rect.X;
        table.SetRow(0, new TableRow(new[] { TableCell.Stepper("50%"), TableCell.Switch(false, "Off") }, Enabled: false));
        Assert.True(knob.Rect.X < on);
        Assert.Contains("Off", layer.VisibleTexts);
    }

    [Fact]
    public void ACellShowsOnlyThePartsOfItsKind()
    {
        UiTable table = new(layer, new UiRect(0f, 0f, 400f, 100f), Columns(TextAlign.Bottom), RowHeight, showHeader: false);
        foreach (bool enabled in new[] { true, false })
        {
            table.SetRow(TableCell.Iconed(UiIcon.Heart, "Health"), enabled);
            Assert.Single(Shown(node => node.Icon == UiIcon.Heart));

            table.SetRow(TableCell.Pips(2, 5, Rgba.White, "Rank"), enabled);
            Assert.Empty(Shown(node => node.Icon == UiIcon.Heart));
            Assert.Equal(5, Shown(node => node.Rect.Width == 12f).Count());

            table.SetRow(TableCell.Pips(1, 3, Rgba.White), enabled);
            Assert.Equal(3, Shown(node => node.Rect.Width == 12f).Count());

            table.SetRow(TableCell.Bar(0.5f, "50", Rgba.White), enabled);
            Assert.Empty(Shown(node => node.Rect.Width == 12f));
            FakeUiNode fill = Shown(node => node.Rect.Height == 6f).Last();
            Assert.Equal(fill.Parent!.Rect.Width / 2f, fill.Rect.Width, 3);

            table.SetRow(TableCell.Plain("Text", Rgba.Black, true), enabled);
            Assert.Empty(Shown(node => node.Rect.Height == 6f));
            Assert.Contains("Text", layer.VisibleTexts);
        }
    }

    [Theory]
    [InlineData(UiPanelShape.Chamfered)]
    [InlineData(UiPanelShape.Open)]
    public void TheSelectedAndHoveredRowsStandOut(UiPanelShape shape)
    {
        UiSkin.Current = shape == UiPanelShape.Chamfered ? UiSkin.Survivor : UiSkin.Hub;
        try
        {
            UiTable table = Table(3);
            PointAtRow(2);
            layer.Pointer.Moved = false;
            table.HandleInput(0.1f, layer.Pointer);
            table.Tick(10f);
            float[] highlights = layer.Nodes.Where(node => node.Rect.Height == RowHeight - 1f).Select(node => node.Color.A).ToArray();

            Assert.True(highlights[0] > highlights[2]);
            Assert.True(highlights[2] > highlights[1]);
        }
        finally
        {
            UiSkin.Current = UiSkin.Default;
        }
    }

    [Fact]
    public void ColumnsShareTheWidthLeftByTheFixedOnes()
    {
        TableColumn[] columns = { new("Name", 200f), new("Wide", Weight: 3f), new("Narrow") };
        _ = new UiTable(layer, new UiRect(0f, 0f, 1010f, 200f), columns, RowHeight);

        Assert.Equal(212f, layer.Labelled("Wide").Rect.X);
        Assert.Equal(812f, layer.Labelled("Narrow").Rect.X);
    }

    [Fact]
    public void TheTableActsAsOneNode()
    {
        IUiTable table = layer.Table(new UiRect(0f, 0f, 400f, 300f), Columns(TextAlign.Left), RowHeight);
        table.Rect = new UiRect(5f, 6f, 400f, 300f);
        table.Alpha = 0.5f;
        table.Scale = 2f;
        table.Visible = false;

        Assert.Equal((new UiRect(5f, 6f, 400f, 300f), 0.5f, 2f, false), (table.Rect, table.Alpha, table.Scale, table.Visible));
        Assert.Equal((layer.Nodes[0].Rect, layer.Nodes[0].Alpha), (table.Rect, table.Alpha));
        table.Remove();
        Assert.True(layer.Nodes[0].Removed);
    }

    private static TableColumn[] Columns(params TextAlign[] aligns) => aligns.Select((align, i) => new TableColumn($"Column {i}", Align: align)).ToArray();

    private static (TableAction Action, int Row) Read(TableEvent input) => (input.Action, input.Row);

    private IEnumerable<FakeUiNode> Shown(Func<FakeUiNode, bool> filter) => layer.Nodes.Where(node => node.IsShown && filter(node));

    private UiTable Table(int rows, int visible = 5)
    {
        UiTable table = new(layer, new UiRect(40f, 40f, 600f, UiType.TableHeight(visible, RowHeight)), Columns(TextAlign.Left), RowHeight);
        table.SetRows(Enumerable.Range(0, rows).Select(i => new TableRow(new[] { TableCell.Plain($"Row {i}") })).ToArray(), 0);
        Assert.Equal(visible, table.VisibleRows);
        return table;
    }

    private TableEvent Press(UiTable table, MenuKey key)
    {
        services.Clock.Frame++;
        services.Keys.Down.Add(key);
        TableEvent result = table.HandleInput(0.01f, layer.Pointer);
        services.Keys.Down.Remove(key);
        table.HandleInput(0.01f, layer.Pointer);
        return result;
    }

    private void PointAtRow(int row) => layer.PointAt(layer.Labelled($"Row {row}"));

    private TableEvent Click(UiTable table, FakeUiNode node)
    {
        layer.PointAt(node);
        layer.Pointer.Pressed = true;
        TableEvent result = table.HandleInput(0.01f, layer.Pointer);
        table.Tick(0.1f);
        layer.Pointer.Pressed = false;
        return result;
    }
}

internal static class UiTableTestExtensions
{
    public static void SetRow(this UiTable table, TableCell cell, bool enabled) => table.SetRows(new[] { new TableRow(new[] { cell }, enabled) }, 0);
}

using System.Numerics;
using GameHub.Common;
using GameHub.Survivor;

namespace GameHub.Shared.Tests;

public class FakeUiLayers : IUiLayers
{
    public Dictionary<string, FakeUiLayer> Layers { get; } = new();

    public FakeUiPointer Pointer { get; } = new();

    public Vector2 Size { get; init; } = new(1920f, 1080f);

    public IUiLayer Layer(string name, UiLayerOrder order, bool hideUnderMenus = true) => Layers[name] = new FakeUiLayer { Pointer = Pointer, Size = Size };
}

public sealed class FakeSurvivorUiBackend : FakeUiLayers, ISurvivorUiBackend
{
    public IEnumerable<string> EngineLines() => Array.Empty<string>();

    public bool CursorShown { get; private set; }

    public void ShowCursor(bool visible) => CursorShown = visible;
}

public sealed class FakeUiLayer : IUiLayer
{
    public Vector2 Size { get; set; } = new(1920f, 1080f);

    public FakeUiPointer Pointer { get; init; } = new();

    public IUiPointer Mouse => Pointer;

    public FakeHubUi HubUi { get; } = new();

    public IHubUi Hub => HubUi;

    public FakeUiMenuList Menu { get; } = new();

    public List<FakeUiNode> Nodes { get; } = new();

    public List<FakeKeyBar> KeyBars { get; } = new();

    public FakeGazeMarker Gaze { get; } = new();

    public bool IsClosed { get; private set; }

    public IEnumerable<string> Texts => TextsOf(Nodes);

    public IEnumerable<string> VisibleTexts => TextsOf(Nodes.Where(node => node.IsShown));

    public int Triangles => Nodes.OfType<FakeUiDrawing>().Sum(drawing => drawing.Recorder.Triangles);

    public FakeUiNode Labelled(string text) => Nodes.First(node => node.Text == text && node.IsShown);

    public FakeKeyBar KeyBarWith(string label) => KeyBars.Last(bar => bar.Hints.Any(hint => hint.Label == label));

    public void PointAt(FakeUiNode node)
    {
        Pointer.Screen = node.Global.Center;
        Pointer.Moved = true;
    }

    public IUiNode Group(UiRect rect, bool clip = false, IUiNode? parent = null) => Add(new FakeUiNode(), rect, parent);

    public IUiBox Solid(UiRect rect, Rgba color, IUiNode? parent = null) => Add(new FakeUiNode { Color = color }, rect, parent);

    public IUiBox Rounded(UiRect rect, Rgba color, float radius, IUiNode? parent = null) => Add(new FakeUiNode { Color = color }, rect, parent);

    public IUiText Text(UiRect rect, float size, bool bold, TextAlign align, Rgba color, IUiNode? parent = null) =>
        Add(new FakeUiNode { FontSize = size, Bold = bold, Align = align, Color = color }, rect, parent);

    public IUiIcon Icon(UiRect rect, UiIcon icon, Rgba color, IUiNode? parent = null) => Add(new FakeUiNode { Icon = icon, Color = color }, rect, parent);

    public IUiDrawing Drawing(UiRect rect, IUiNode? parent = null) => Add(new FakeUiDrawing(), rect, parent);

    public IUiMenuList MenuList(UiRect rect, int visibleRows, float rowHeight, float labelSize) => Menu;

    public IUiGazeMarker GazeMarker() => Gaze;

    public IKeyBar KeyBar()
    {
        FakeKeyBar bar = new();
        KeyBars.Add(bar);
        return bar;
    }

    public IScrim Scrim(float opacity) => new FakeScrim();

    public void Close()
    {
        IsClosed = true;
        foreach (FakeUiDrawing drawing in Nodes.OfType<FakeUiDrawing>())
            drawing.Recorder.IsClosed = true;
    }

    private static IEnumerable<string> TextsOf(IEnumerable<FakeUiNode> nodes) => nodes.Select(node => node.Text).Where(text => text.Length > 0)
        .Concat(nodes.OfType<FakeUiDrawing>().Where(drawing => drawing.Visible).SelectMany(drawing => drawing.Recorder.Texts));

    private T Add<T>(T node, UiRect rect, IUiNode? parent)
        where T : FakeUiNode
    {
        node.Rect = rect;
        node.Parent = parent is null ? null : (FakeUiNode)parent;
        Nodes.Add(node);
        return node;
    }
}

public class FakeUiNode : IUiBox, IUiText, IUiIcon
{
    public FakeUiNode? Parent { get; set; }

    public bool Removed { get; private set; }

    public bool IsShown => Visible && !Removed && Parent?.IsShown != false;

    public UiRect Global => Parent is { } parent ? Rect.Offset(parent.Global.Position) : Rect;

    public UiRect Rect { get; set; }

    public bool Visible { get; set; } = true;

    public float Alpha { get; set; } = 1f;

    public float Scale { get; set; } = 1f;

    public Rgba Color { get; set; }

    public string Text { get; set; } = string.Empty;

    public bool Wrap { get; set; }

    public bool Bold { get; set; }

    public TextAlign Align { get; set; }

    public float FontSize { get; set; }

    public int Outline { get; set; }

    public UiIcon Icon { get; set; }

    public Vector2 Measure(string text, float maxWidth = -1f) => new(text.Length * 10f, 20f);

    public void Remove() => Removed = true;
}

public sealed class FakeUiDrawing : FakeUiNode, IUiDrawing
{
    public TextCanvas Recorder { get; } = new();

    public UiMeshCanvas Canvas => Recorder;
}

public sealed class TextCanvas : UiMeshCanvas
{
    public List<string> Texts { get; } = new();

    public List<Vector2> Points { get; } = new();

    public int Triangles { get; private set; }

    public bool IsClosed { get; set; }

    public override Vector2 MeasureText(string text, int fontSize) => new(text.Length * fontSize * 0.5f, fontSize);

    protected override void OnBegin()
    {
        ObjectDisposedException.ThrowIf(IsClosed, this);
        Texts.Clear();
        Points.Clear();
        Triangles = 0;
    }

    protected override void Submit(ReadOnlySpan<Vector2> mesh, ReadOnlySpan<Rgba> shades, ReadOnlySpan<int> order)
    {
        foreach (Vector2 point in mesh)
        {
            if (!float.IsFinite(point.X) || !float.IsFinite(point.Y))
                throw new InvalidOperationException($"The mesh has the point {point}");
            Points.Add(point);
        }

        Triangles += order.Length / 3;
    }

    protected override void DrawText(Matrix3x2 transform, Vector2 baseline, string text, int fontSize, Rgba color, int outlineSize, Rgba outlineColor) => Texts.Add(text);
}

public sealed class FakeUiPointer : IUiPointer
{
    public Vector2 Screen { get; set; }

    public bool CursorVisible { get; set; } = true;

    public bool Moved { get; set; }

    public bool Pressed { get; set; }

    public bool Held { get; set; }

    public float Scroll { get; set; }

    public void Tick()
    {
    }

    public bool IsOver(IUiNode node) => Find(node) is { IsShown: true } shown && shown.Global.Contains(Screen);

    public float DistanceTo(IUiNode node)
    {
        if (Find(node) is not { IsShown: true } shown)
            return float.PositiveInfinity;

        UiRect rect = shown.Global;
        return Vector2.Distance(Screen, Vector2.Clamp(Screen, rect.Position, rect.End));
    }

    private static FakeUiNode? Find(IUiNode node) => node as FakeUiNode;
}

public sealed class FakeUiMenuList : IUiMenuList
{
    private MenuAction next;

    public bool AllowBack { get; set; }

    public int Selected { get; private set; }

    public List<MenuEntry> Items { get; } = new();

    public UiRect Rect { get; private set; }

    public void Place(UiRect rect) => Rect = rect;

    public int Row(string label) => Items.FindIndex(item => item.Label == label);

    public void Confirm(int row) => Press(row, MenuAction.Confirmed);

    public void Confirm(string label)
    {
        int row = Row(label);
        Assert.True(row >= 0, $"No row {label}");
        Confirm(row);
    }

    public void Press(int row, MenuAction action)
    {
        Selected = row;
        next = action;
    }

    public MenuAction HandleInput(float deltaTime, IPointer mouse)
    {
        MenuAction action = next;
        next = MenuAction.None;
        return action;
    }

    public void SetItem(int index, MenuEntry item) => Items[index] = item;

    public void SetItems(IReadOnlyList<MenuEntry> items, int selected)
    {
        Items.Clear();
        Items.AddRange(items);
        Selected = selected;
    }

    public void SelectItem(int index) => Selected = index;

    public void Tick(float deltaTime)
    {
    }
}

public sealed class FakeGazeMarker : IUiGazeMarker
{
    public (float X, float Y)? Point { get; private set; }

    public void Show((float X, float Y)? point, float progress, float deltaTime) => Point = point;
}

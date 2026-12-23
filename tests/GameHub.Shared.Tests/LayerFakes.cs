using System.Numerics;
using GameHub.Common;
using GameHub.Survivor;

namespace GameHub.Shared.Tests;

public class FakeUiLayers : IUiLayers
{
    public Dictionary<string, FakeUiLayer> Layers { get; } = new();

    public FakeUiPointer Pointer { get; } = new();

    public IUiLayer Layer(string name, UiLayerOrder order, bool hideUnderMenus = true) => Layers[name] = new FakeUiLayer { Pointer = Pointer };
}

public sealed class FakeSurvivorUiBackend : FakeUiLayers, ISurvivorUiBackend
{
    public IEnumerable<string> EngineLines() => Array.Empty<string>();

    public void ShowCursor(bool visible)
    {
    }
}

public sealed class FakeUiLayer : IUiLayer
{
    public Vector2 Size => new(1920f, 1080f);

    public FakeUiPointer Pointer { get; init; } = new();

    public IUiPointer Mouse => Pointer;

    public IHubUi Hub { get; } = new FakeHubUi();

    public FakeUiMenuList Menu { get; } = new();

    public List<FakeUiNode> Nodes { get; } = new();

    public bool IsClosed { get; private set; }

    public IEnumerable<string> Texts => Nodes.Select(node => node.Text).Where(text => text.Length > 0)
        .Concat(Nodes.OfType<FakeUiDrawing>().Where(drawing => drawing.Visible).SelectMany(drawing => drawing.Recorder.Texts));

    public IUiNode Group(UiRect rect, bool clip = false, IUiNode? parent = null) => Add(new FakeUiNode(), rect);

    public IUiBox Solid(UiRect rect, Rgba color, IUiNode? parent = null) => Add(new FakeUiNode(), rect);

    public IUiBox Rounded(UiRect rect, Rgba color, float radius, IUiNode? parent = null) => Add(new FakeUiNode(), rect);

    public IUiText Text(UiRect rect, float size, bool bold, TextAlign align, Rgba color, IUiNode? parent = null) => Add(new FakeUiNode(), rect);

    public IUiIcon Icon(UiRect rect, UiIcon icon, Rgba color, IUiNode? parent = null) => Add(new FakeUiNode(), rect);

    public IUiDrawing Drawing(UiRect rect, IUiNode? parent = null) => Add(new FakeUiDrawing(), rect);

    public IUiMenuList MenuList(UiRect rect, int visibleRows, float rowHeight, float labelSize) => Menu;

    public IUiGazeMarker GazeMarker() => new FakeGazeMarker();

    public IKeyBar KeyBar() => new FakeKeyBar();

    public IScrim Scrim(float opacity) => new FakeScrim();

    public void Close()
    {
        IsClosed = true;
        foreach (FakeUiDrawing drawing in Nodes.OfType<FakeUiDrawing>())
            drawing.Recorder.IsClosed = true;
    }

    private T Add<T>(T node, UiRect rect)
        where T : FakeUiNode
    {
        node.Rect = rect;
        Nodes.Add(node);
        return node;
    }
}

public class FakeUiNode : IUiBox, IUiText, IUiIcon
{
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

    public void Remove()
    {
    }
}

public sealed class FakeUiDrawing : FakeUiNode, IUiDrawing
{
    public TextCanvas Recorder { get; } = new();

    public UiMeshCanvas Canvas => Recorder;
}

public sealed class TextCanvas : UiMeshCanvas
{
    public List<string> Texts { get; } = new();

    public int Triangles { get; private set; }

    public bool IsClosed { get; set; }

    public override Vector2 MeasureText(string text, int fontSize) => new(text.Length * fontSize * 0.5f, fontSize);

    protected override void OnBegin()
    {
        ObjectDisposedException.ThrowIf(IsClosed, this);
        Texts.Clear();
        Triangles = 0;
    }

    protected override void Submit(ReadOnlySpan<Vector2> mesh, ReadOnlySpan<Rgba> shades, ReadOnlySpan<int> order) => Triangles += order.Length / 3;

    protected override void DrawText(Matrix3x2 transform, Vector2 baseline, string text, int fontSize, Rgba color, int outlineSize, Rgba outlineColor) => Texts.Add(text);
}

public sealed class FakeUiPointer : IUiPointer
{
    public Vector2 Screen { get; set; }

    public bool CursorVisible => true;

    public bool Moved { get; set; }

    public bool Pressed { get; set; }

    public bool Held { get; set; }

    public float Scroll => 0f;

    public void Tick()
    {
    }

    public bool IsOver(IUiNode node) => node.Rect.Contains(Screen);

    public float DistanceTo(IUiNode node) => Vector2.Distance(Screen, Vector2.Clamp(Screen, new Vector2(node.Rect.X, node.Rect.Y), new Vector2(node.Rect.X + node.Rect.Width, node.Rect.Y + node.Rect.Height)));
}

public sealed class FakeUiMenuList : IUiMenuList
{
    private MenuAction next;

    public bool AllowBack { get; set; }

    public int Selected { get; private set; }

    public void Confirm(int row)
    {
        Selected = row;
        next = MenuAction.Confirmed;
    }

    public MenuAction HandleInput(float deltaTime, IPointer mouse)
    {
        MenuAction action = next;
        next = MenuAction.None;
        return action;
    }

    public void SetItem(int index, MenuEntry item)
    {
    }

    public void SetItems(IReadOnlyList<MenuEntry> items, int selected) => Selected = selected;

    public void SelectItem(int index) => Selected = index;

    public void Tick(float deltaTime)
    {
    }
}

public sealed class FakeGazeMarker : IUiGazeMarker
{
    public void Show((float X, float Y)? point, float progress, float deltaTime)
    {
    }
}

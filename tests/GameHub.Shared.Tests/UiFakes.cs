using GameHub.Common;

namespace GameHub.Shared.Tests;

public sealed class FakeHubUi : IHubUi
{
    public Dictionary<string, FakeListScreen> Screens { get; } = new();

    public FakeTabStrip Tabs { get; } = new();

    public object ChevronIcon { get; } = new();

    public object PlayIcon { get; } = new();

    public object ResetIcon { get; } = new();

    public object CheckedIcon { get; } = new();

    public object UncheckedIcon { get; } = new();

    public IScrim Scrim(float opacity) => new FakeScrim();

    public IListScreen ListScreen(string name, int rows, float width = 640f, float headerHeight = 0f)
    {
        FakeListScreen screen = new();
        Screens[name] = screen;
        return screen;
    }

    public IKeyBar KeyBar() => new FakeKeyBar();

    public ITabStrip TabStrip(IListScreen screen, float height, IReadOnlyList<string> names) => Tabs;

    public string Bold(string text) => text;

    public object CaptureCursor() => new();

    public void RestoreCursor(object state)
    {
    }
}

public sealed class FakeListScreen : IListScreen
{
    private IReadOnlyList<MenuEntry> entries = Array.Empty<MenuEntry>();

    public bool IsVisible { get; private set; }

    public FakeMenuList Menu { get; } = new();

    public IMenuList List => Menu;

    public int Row(string label) => entries.ToList().FindIndex(entry => entry.Label == label);

    public string Detail(string label) => entries.First(entry => entry.Label == label).Detail;

    public string Footer { get; private set; } = string.Empty;

    public MenuEntry Entry(string label)
    {
        int row = Row(label);
        return Menu.Items.TryGetValue(row, out MenuEntry item) ? item : entries[row];
    }

    public object? Icon(string label)
    {
        int row = Row(label);
        return Menu.Items.TryGetValue(row, out MenuEntry item) ? item.Icon : entries[row].Icon;
    }

    public void Show(string heading, IReadOnlyList<MenuEntry> entries, int selected)
    {
        this.entries = entries.ToArray();
        Menu.Items.Clear();
        IsVisible = true;
    }

    public void SetVisible(bool visible) => IsVisible = visible;

    public void SetFooter(string text) => Footer = text;

    public void SetHeaderText(string text)
    {
    }

    public void Hide() => IsVisible = false;

    public void Tick(float deltaTime)
    {
    }
}

public sealed class FakeMenuList : IMenuList
{
    private MenuAction next;

    public bool AllowBack { get; set; }

    public int Selected { get; private set; }

    public Dictionary<int, MenuEntry> Items { get; } = new();

    public void Confirm(int row) => Press(row, MenuAction.Confirmed);

    public void Press(int row, MenuAction action)
    {
        Selected = row;
        next = action;
    }

    public void Back() => next = MenuAction.Back;

    public MenuAction HandleInput(float deltaTime, IPointer mouse)
    {
        MenuAction action = next;
        next = MenuAction.None;
        return action;
    }

    public void SetItem(int index, MenuEntry item) => Items[index] = item;
}

public sealed class FakeScrim : IScrim
{
    public void Show(bool visible, float fadeSeconds = 0f)
    {
    }

    public void Tick(float deltaTime)
    {
    }
}

public sealed class FakeKeyBar : IKeyBar
{
    public void SetVisible(bool visible)
    {
    }

    public void SetHints(IReadOnlyList<KeyHint> hints)
    {
    }

    public int Clicked(IPointer mouse) => 0;
}

public sealed class FakeTabStrip : ITabStrip
{
    private int? pressed;

    public int Selected { get; private set; }

    public void Press(int index) => pressed = index;

    public void Layout()
    {
    }

    public void SelectTab(int index) => Selected = index;

    public bool HandleInput(IPointer mouse)
    {
        if (pressed is not { } index)
            return false;

        pressed = null;
        Selected = index;
        return true;
    }

    public void Tick(float deltaTime)
    {
    }
}

public sealed class FakePointer : IPointer
{
    public bool Moved => false;

    public bool Pressed => false;

    public bool Held => false;

    public float Scroll => 0f;
}

public sealed class FakeUFeelViews : IUFeelViews
{
    public ICameraPanel CameraPanel() => new FakeCameraPanel();

    public FakeToast Message { get; } = new();

    public IToast Toast() => Message;

    public IEyeTrackingCalibrationView EyeTrackingCalibration() => new FakeCalibrationView();

    public IEmotionCalibrationView EmotionCalibration() => new FakeCalibrationView();

    public IUiLayer HandLayer() => new FakeUiLayer();

    public IUiLayer EyeLayer() => new FakeUiLayer();
}

public sealed class FakeCameraPanel : ICameraPanel
{
    public bool IsVisible => false;

    public void Toggle()
    {
    }

    public void Tick()
    {
    }
}

public sealed class FakeToast : IToast
{
    public string? Text { get; private set; }

    public void Show(string message, float seconds) => Text = message;

    public void Hide()
    {
    }

    public void Tick(float deltaTime)
    {
    }
}

public sealed class FakeCalibrationView : IEyeTrackingCalibrationView, IEmotionCalibrationView
{
    public void SetVisible(bool visible)
    {
    }

    public void Draw(float x, float y, float pulse, string instruction, string status)
    {
    }

    public void Draw(string emotion, string instruction, string status, float progress)
    {
    }
}

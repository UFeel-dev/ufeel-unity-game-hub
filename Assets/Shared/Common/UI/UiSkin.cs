namespace GameHub.Common
{
    public enum UiPanelShape
    {
        Plain,
        Chamfered,
        Open,
    }

    public enum UiMarker
    {
        Arrow,
        Hexagon,
        Door,
        Heartbeat,
        Firefly,
        Flag,
    }

    public sealed class UiSkin
    {
        public UiSkin(Rgba accent, Rgba ink, Rgba inkDim, Rgba fill, UiPanelShape panel, UiMarker marker)
        {
            Accent = accent;
            Ink = ink;
            InkDim = inkDim;
            Fill = fill;
            Panel = panel;
            Marker = marker;
        }

        public static UiSkin Default { get; } = new(UiPalette.Accent, UiPalette.Text, UiPalette.TextDim, UiPalette.Backdrop, UiPanelShape.Plain, UiMarker.Arrow);

        public static UiSkin Survivor { get; } = new(new Rgba(0.36f, 0.78f, 0.66f), UiPalette.Text, UiPalette.TextDim, new Rgba(0.045f, 0.075f, 0.075f), UiPanelShape.Chamfered, UiMarker.Hexagon);

        public static UiSkin Hub { get; } = new(new Rgba(0.93f, 0.91f, 0.86f), new Rgba(0.93f, 0.91f, 0.86f), UiPalette.TextDim, UiPalette.Backdrop, UiPanelShape.Open, UiMarker.Door);

        public static UiSkin Hush { get; } = new(new Rgba(1f, 0.72f, 0.45f), new Rgba(0.96f, 0.9f, 0.82f), new Rgba(0.72f, 0.64f, 0.55f), new Rgba(0.05f, 0.03f, 0.016f), UiPanelShape.Open, UiMarker.Heartbeat);

        public static UiSkin Fireflies { get; } = new(new Rgba(1f, 0.8f, 0.42f), new Rgba(0.92f, 0.95f, 0.92f), new Rgba(0.62f, 0.7f, 0.72f), new Rgba(0.02f, 0.045f, 0.06f), UiPanelShape.Open, UiMarker.Firefly);

        public static UiSkin Semaphore { get; } = new(new Rgba(0.5f, 0.83f, 1f), new Rgba(0.93f, 0.96f, 0.98f), new Rgba(0.68f, 0.76f, 0.81f), new Rgba(0.03f, 0.07f, 0.1f), UiPanelShape.Open, UiMarker.Flag);

        public static UiSkin Current { get; set; } = Default;

        public Rgba Accent { get; }

        public Rgba Ink { get; }

        public Rgba InkDim { get; }

        public Rgba Fill { get; }

        public UiPanelShape Panel { get; }

        public UiMarker Marker { get; }

        public UiIcon MarkerIcon => Marker switch
        {
            UiMarker.Hexagon => UiIcon.Hexagon,
            UiMarker.Door => UiIcon.Door,
            UiMarker.Firefly => UiIcon.Circle,
            UiMarker.Flag => UiIcon.Triangle,
            _ => UiIcon.Play,
        };

        public UiSkin WithAccent(Rgba accent) => new(accent, Ink, InkDim, Fill, Panel, Marker);
    }
}

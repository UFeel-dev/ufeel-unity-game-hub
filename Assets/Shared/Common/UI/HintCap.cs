using System;

namespace GameHub.Common
{
    public enum CapShape
    {
        Key,
        Arrow,
        FaceButton,
        SmallButton,
        Shoulder,
        Trigger,
        Stick,
        Dpad,
    }

    [Flags]
    public enum CapDirections
    {
        None = 0,
        Up = 1,
        Down = 1 << 1,
        Left = 1 << 2,
        Right = 1 << 3,
    }

    /// <summary>One key cap of a key bar: its shape, its text, and the directions an arrow, stick or D-pad shows.</summary>
    public readonly struct HintCap
    {
        public HintCap(CapShape shape, string text, CapDirections directions = CapDirections.None)
        {
            Shape = shape;
            Text = text;
            Directions = directions;
        }

        public CapShape Shape { get; }

        public string Text { get; }

        public CapDirections Directions { get; }

        public static HintCap OfKey(string text)
        {
            CapDirections direction = DirectionOf(text);
            return direction == CapDirections.None ? new HintCap(CapShape.Key, text) : new HintCap(CapShape.Arrow, text, direction);
        }

        public static HintCap OfButton(PadButton button, PadStyle style)
        {
            string label = PadBindings.Label(button, style);
            return button switch
            {
                PadButton.A or PadButton.B or PadButton.X or PadButton.Y => new HintCap(CapShape.FaceButton, label),
                PadButton.Select or PadButton.Start => new HintCap(CapShape.SmallButton, label),
                PadButton.LeftShoulder or PadButton.RightShoulder => new HintCap(CapShape.Shoulder, label),
                PadButton.LeftTrigger or PadButton.RightTrigger => new HintCap(CapShape.Trigger, label),
                _ => new HintCap(CapShape.Dpad, string.Empty, DirectionOf(label)),
            };
        }

        public static CapDirections DirectionOf(string key)
        {
            return key switch
            {
                KeyHint.Up => CapDirections.Up,
                KeyHint.Down => CapDirections.Down,
                KeyHint.Left => CapDirections.Left,
                KeyHint.Right => CapDirections.Right,
                _ => CapDirections.None,
            };
        }
    }
}

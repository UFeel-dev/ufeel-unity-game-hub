using GameHub.Common;

namespace GameHub.Maze
{
    public static class RoomKindStyle
    {
        private static readonly Rgba HintColor = new(0.3f, 0.85f, 0.95f);
        private static readonly Rgba BonusColor = new(1f, 0.58f, 0.22f);

        public static Rgba? ColorOf(RoomKind kind) => kind switch
        {
            RoomKind.Start => UiPalette.TextDim,
            RoomKind.Exit => UiPalette.Accent,
            RoomKind.Hint => HintColor,
            RoomKind.Trap => UiPalette.Danger,
            RoomKind.Bonus => BonusColor,
            _ => null,
        };

        public static string LabelOf(RoomKind kind) => kind switch
        {
            RoomKind.Start => "Start",
            RoomKind.Exit => "Exit",
            RoomKind.Hint => "Hint: shows the way out",
            RoomKind.Trap => "Trap: back to start",
            RoomKind.Bonus => "Bonus: reveals the map",
            _ => string.Empty,
        };
    }
}

namespace GameHub.Common
{
    public readonly struct MenuEntry
    {
        public MenuEntry(string label, string detail = "", string caption = "", object? icon = null, bool isEnabled = true)
        {
            Label = label;
            Detail = detail;
            Caption = caption;
            Icon = icon;
            IsEnabled = isEnabled;
        }

        public string Label { get; }

        public string Detail { get; }

        public string Caption { get; }

        /// <summary>Gets the engine image: a Sprite in Unity, a Texture2D in Godot.</summary>
        public object? Icon { get; }

        public bool IsEnabled { get; }
    }
}

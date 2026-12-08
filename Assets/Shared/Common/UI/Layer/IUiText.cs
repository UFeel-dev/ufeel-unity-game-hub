using System.Numerics;

namespace GameHub.Common
{
    public interface IUiText : IUiNode
    {
        string Text { get; set; }

        Rgba Color { get; set; }

        bool Wrap { get; set; }

        bool Bold { get; set; }

        TextAlign Align { get; set; }

        float FontSize { get; set; }

        int Outline { get; set; }

        Vector2 Measure(string text, float maxWidth = -1f);
    }
}

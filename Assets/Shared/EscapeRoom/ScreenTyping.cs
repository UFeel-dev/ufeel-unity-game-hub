using System;
using System.Text;

namespace GameHub.EscapeRoom
{
    public sealed class ScreenTyping
    {
        private const char Cursor = '_';
        private const float CharactersPerSecond = 14f;
        private const float BlinkSeconds = 0.5f;

        private readonly string text;

        public ScreenTyping(string text, int columns)
        {
            this.text = Wrap(text, columns);
        }

        public string At(float seconds)
        {
            int typed = Math.Clamp((int)(seconds * CharactersPerSecond), 0, text.Length);
            bool showsCursor = typed < text.Length || (int)(seconds / BlinkSeconds) % 2 == 0;
            return showsCursor ? text[..typed] + Cursor : text[..typed];
        }

        private static string Wrap(string text, int columns)
        {
            StringBuilder wrapped = new(text.Length);
            int column = 0;
            foreach (string word in text.Split(' '))
            {
                if (column > 0)
                {
                    bool fits = column + 1 + word.Length <= columns;
                    wrapped.Append(fits ? ' ' : '\n');
                    column = fits ? column + 1 : 0;
                }

                wrapped.Append(word);
                column += word.Length;
            }

            return wrapped.ToString();
        }
    }
}

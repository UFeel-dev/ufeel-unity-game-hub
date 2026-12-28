using System;
using System.Collections.Generic;

namespace GameHub.EscapeRoom
{
    public static class BoardWriting
    {
        private const string LineBreak = "\n";

        public static (string Left, string Right) Split(string text, float boardWidth, Func<string, float> measure)
        {
            string[] words = text.Split(' ');
            for (int lines = 1; lines * 2 <= words.Length; lines++)
            {
                List<string>? pieces = Balance(words, 0, lines * 2, boardWidth, measure).Pieces;
                if (pieces != null)
                    return Boards(pieces);
            }

            return Boards(words);
        }

        private static (float Cost, List<string>? Pieces) Balance(string[] words, int start, int count, float boardWidth, Func<string, float> measure)
        {
            if (count == 0)
                return start == words.Length ? (0f, new List<string>()) : (0f, null);

            (float Cost, List<string>? Pieces) best = (float.MaxValue, null);
            for (int end = start + 1; end <= words.Length - count + 1; end++)
            {
                string piece = string.Join(' ', words[start..end]);
                float width = measure(piece);
                if (width > boardWidth)
                    break;

                (float cost, List<string>? pieces) = Balance(words, end, count - 1, boardWidth, measure);
                cost += width * width;
                if (pieces == null || cost >= best.Cost)
                    continue;

                pieces.Insert(0, piece);
                best = (cost, pieces);
            }

            return best;
        }

        private static (string Left, string Right) Boards(IReadOnlyList<string> pieces)
        {
            List<string>[] boards = { new(), new() };
            for (int i = 0; i < pieces.Count; i++)
                boards[i % 2].Add(pieces[i]);

            return (string.Join(LineBreak, boards[0]), string.Join(LineBreak, boards[1]));
        }
    }
}

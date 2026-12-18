using System.Collections.Generic;

namespace GameHub.Maze
{
    public sealed class MazeLevelInfo
    {
        public MazeLevelInfo(IReadOnlyList<MazeEmotionChip> emotions, float? bestSeconds)
        {
            Emotions = emotions;
            BestSeconds = bestSeconds;
        }

        public IReadOnlyList<MazeEmotionChip> Emotions { get; }

        public float? BestSeconds { get; }

        public MazeEmotionChip? NewEmotion
        {
            get
            {
                foreach (MazeEmotionChip chip in Emotions)
                {
                    if (chip.IsNew)
                        return chip;
                }

                return null;
            }
        }
    }
}

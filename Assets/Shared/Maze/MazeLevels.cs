using System;
using System.Collections.Generic;
using System.Linq;
using GameHub.Platform;
using UFeel;

namespace GameHub.Maze
{
    public sealed class MazeLevels
    {
        private readonly IReadOnlyList<MazeRules> levels;
        private readonly MazeRules unlimited;
        private readonly IReadOnlyList<MazeEmotion> emotions;
        private readonly int startSize;
        private readonly int maxSize;

        public MazeLevels(IReadOnlyList<MazeRules> levels, MazeRules unlimited, IReadOnlyList<MazeEmotion> emotions, int unlimitedStartSize, int unlimitedMaxSize)
        {
            this.levels = levels;
            this.unlimited = unlimited;
            this.emotions = emotions;
            startSize = unlimitedStartSize;
            maxSize = Math.Max(unlimitedStartSize, unlimitedMaxSize);
        }

        public int Count => levels.Count;

        public MazeRules RulesOf(MazeRun run) => run.IsUnlimited ? unlimited : levels[run.LevelIndex];

        public int SizeOf(MazeRun run) => run.IsUnlimited ? Math.Min(startSize + run.Round, maxSize) : levels[run.LevelIndex].Size;

        public List<MazeEmotion> EmotionsOf(MazeRules rules)
        {
            List<MazeEmotion> result = new();
            foreach (MazeEmotion emotion in emotions)
            {
                if (rules.Emotions.Contains(emotion.Type) && !result.Exists(other => other.Type == emotion.Type))
                    result.Add(emotion);
            }

            if (result.Count == 0)
            {
                HubServices.Log.Failure($"A maze level uses no emotion of the catalog, using {emotions[0].Name}.");
                result.Add(emotions[0]);
            }

            return result;
        }

        public List<MazeLevelInfo> Infos()
        {
            List<MazeLevelInfo> infos = new();
            List<EmotionType> previous = new();
            for (int i = 0; i <= levels.Count; i++)
            {
                bool isUnlimited = i == levels.Count;
                List<MazeEmotion> used = EmotionsOf(isUnlimited ? unlimited : levels[i]);
                List<MazeEmotionChip> chips = used.ConvertAll(emotion => new MazeEmotionChip(emotion.Name, emotion.Color, i > 0 && !isUnlimited && !previous.Contains(emotion.Type)));
                previous = used.ConvertAll(emotion => emotion.Type);
                infos.Add(new MazeLevelInfo(chips, isUnlimited ? null : MazeSave.BestTime(i)));
            }

            return infos;
        }
    }
}

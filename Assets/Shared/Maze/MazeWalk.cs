using System.Collections.Generic;
using UFeel;

namespace GameHub.Maze
{
    internal sealed class MazeWalk
    {
        private readonly HashSet<MazeRoom> usedBonuses = new();

        public MazeWalk(MazeRun run, IReadOnlyList<MazeEmotion> emotions, MazeGrid grid, MazeHud hud)
        {
            Run = run;
            Grid = grid;
            Hud = hud;
            Map = new MazeMap(grid);
            Room = grid.Start;
            Emotions = emotions;
        }

        public MazeRun Run { get; }

        public MazeGrid Grid { get; }

        public MazeHud Hud { get; }

        public MazeMap Map { get; }

        public IReadOnlyList<MazeEmotion> Emotions { get; }

        public Dictionary<EmotionType, float> Levels { get; } = new();

        public MazeRoom Room { get; private set; }

        public Direction? EntrySide { get; private set; }

        public bool IsHintShown { get; set; }

        public bool IsWon { get; set; }

        public float Seconds { get; set; }

        public float WonSeconds { get; set; }

        public float LeaveSeconds { get; set; }

        public bool TakeBonus(MazeRoom room) => usedBonuses.Add(room);

        public void Enter(MazeRoom room, Direction? entrySide)
        {
            Room = room;
            EntrySide = entrySide;
            IsHintShown = false;
            foreach (MazeEmotion emotion in Emotions)
                Levels[emotion.Type] = 0f;
            Map.Visit(room);
        }
    }
}

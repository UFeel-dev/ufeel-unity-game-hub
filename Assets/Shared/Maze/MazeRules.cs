using System;
using System.Collections.Generic;
using UFeel;

namespace GameHub.Maze
{
    public sealed class MazeRules
    {
        public int Size { get; init; } = 3;

        public IReadOnlyCollection<EmotionType> Emotions { get; init; } = Array.Empty<EmotionType>();

        public float LoopRatio { get; init; }

        public float ClosingChance { get; init; }

        public float OneWayChance { get; init; }

        public int HintRooms { get; init; }

        public int TrapRooms { get; init; }

        public int BonusRooms { get; init; }

        public float SquareWeight { get; init; } = 1f;

        public float RectangleWeight { get; init; }

        public float CircleWeight { get; init; }

        public float TriangleWeight { get; init; }

        public float WeightOf(RoomShape shape) => shape switch
        {
            RoomShape.Rectangle => RectangleWeight,
            RoomShape.Circle => CircleWeight,
            RoomShape.Triangle => TriangleWeight,
            _ => SquareWeight,
        };
    }
}

using System;
using System.Collections.Generic;
using GameHub.Common;
using UFeel;

namespace GameHub.Maze
{
    public sealed class MazeEmotion
    {
        public MazeEmotion(EmotionType type, Rgba color)
        {
            Type = type;
            Color = color;
        }

        public EmotionType Type { get; }

        public Rgba Color { get; }

        public string Name => Type.ToString();

        public static MazeEmotion Pick(IReadOnlyList<MazeEmotion> emotions, Random random) => emotions[random.Next(emotions.Count)];

        public static MazeEmotion PickExcept(IReadOnlyList<MazeEmotion> emotions, EmotionType excluded, Random random)
        {
            List<MazeEmotion> others = new();
            foreach (MazeEmotion emotion in emotions)
            {
                if (emotion.Type != excluded)
                    others.Add(emotion);
            }

            return Pick(others.Count > 0 ? others : emotions, random);
        }
    }
}

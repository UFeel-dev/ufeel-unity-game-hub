using System.Collections.Generic;
using UFeel;

namespace GameHub.Animals
{
    public sealed class AnimalDefinition
    {
        public static readonly IReadOnlyList<AnimalDefinition> All = new AnimalDefinition[]
        {
            new(AnimalType.Cat, EmotionType.Happy, "happiness", 35f),
            new(AnimalType.Deer, EmotionType.Surprised, "surprise", 40f),
            new(AnimalType.Tiger, EmotionType.Angry, "anger", 50f),
            new(AnimalType.Penguin, EmotionType.Sad, "sadness", 60f),
            new(AnimalType.Spider, EmotionType.Fearful, "fear", 75f),
        };

        private AnimalDefinition(AnimalType type, EmotionType emotion, string emotionLabel, float levelSeconds)
        {
            Type = type;
            Emotion = emotion;
            EmotionLabel = emotionLabel;
            LevelSeconds = levelSeconds;
        }

        public AnimalType Type { get; }

        public EmotionType Emotion { get; }

        public string EmotionLabel { get; }

        public float LevelSeconds { get; }
    }
}

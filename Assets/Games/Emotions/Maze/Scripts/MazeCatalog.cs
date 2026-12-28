using System.Collections.Generic;
using GameHub.Common;
using UFeel;
using UnityEngine;

namespace GameHub.Maze
{
    [CreateAssetMenu(fileName = "MazeCatalog", menuName = "GameHub/Maze/Catalog")]
    public sealed class MazeCatalog : ScriptableObject
    {
        [SerializeField] private List<MazeLevelDefinition> levels = new();

        [Tooltip("Emotions available to the levels, with their door colour.")]
        [SerializeField]
        private List<EmotionInfo> emotions = new()
        {
            new(EmotionType.Happy, new Color(1f, 0.84f, 0.25f, 1f)),
            new(EmotionType.Surprised, new Color(1f, 0.45f, 0.75f, 1f)),
            new(EmotionType.Sad, new Color(0.25f, 0.55f, 1f, 1f)),
            new(EmotionType.Angry, new Color(0.95f, 0.25f, 0.2f, 1f)),
            new(EmotionType.Fearful, new Color(0.6f, 0.4f, 1f, 1f)),
            new(EmotionType.Disgusted, new Color(0.55f, 0.78f, 0.2f, 1f)),
        };

        [Header("Unlimited mode")]
        [Tooltip("Rules used by the Unlimited mode. Its size is ignored.")]
        [SerializeField] private MazeLevelDefinition unlimited;
        [Tooltip("Size of the first Unlimited maze. It grows by one room per side after each cleared maze.")]
        [SerializeField, Range(MazeLevelDefinition.MinSize, MazeLevelDefinition.MaxSize)] private int unlimitedStartSize = 5;
        [SerializeField, Range(MazeLevelDefinition.MinSize, MazeLevelDefinition.MaxSize)] private int unlimitedMaxSize = 10;

        public MazeLevels ToShared() => new(
            levels.ConvertAll(level => level.ToRules()),
            unlimited.ToRules(),
            emotions.ConvertAll(emotion => emotion.ToShared()),
            unlimitedStartSize,
            unlimitedMaxSize);

        [ContextMenu("Reset saved progress")]
        private void ResetProgress()
        {
            MazeSave.Reset(new UnityServices.Preferences());
        }
    }
}

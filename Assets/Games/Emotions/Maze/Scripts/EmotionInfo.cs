using System;
using GameHub.Common;
using UFeel;
using UnityEngine;

namespace GameHub.Maze
{
    [Serializable]
    public struct EmotionInfo
    {
        [SerializeField] private EmotionType emotion;
        [SerializeField] private Color color;

        public EmotionInfo(EmotionType emotion, Color color)
        {
            this.emotion = emotion;
            this.color = color;
        }

        public readonly MazeEmotion ToShared() => new(emotion, color.ToRgba());
    }
}

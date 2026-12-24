using System.Collections.Generic;
using GameHub.Common;
using UnityEngine;

namespace GameHub.Maze
{
    public sealed class MazeIcons
    {
        private readonly List<Object> owned = new();
        private readonly Dictionary<RoomKind, Sprite> kinds = new();

        public MazeIcons()
        {
            foreach (RoomKind kind in MazeMap.LegendKinds)
                kinds[kind] = Create(MazeIconImages.Of(kind)!);
            TriangleRoom = Create(MazeIconImages.TriangleRoom());
            Player = Create(MazeIconImages.Player());
            ViewCone = Create(MazeIconImages.ViewCone());
        }

        public Sprite TriangleRoom { get; }

        public Sprite Player { get; }

        public Sprite ViewCone { get; }

        public Sprite? Of(RoomKind kind) => kinds.TryGetValue(kind, out Sprite icon) ? icon : null;

        public void Release()
        {
            foreach (Object item in owned)
                Object.Destroy(item);
            owned.Clear();
        }

        private Sprite Create(PixelImage image)
        {
            Texture2D texture = PixelTextures.Create("MazeIcon", image, TextureWrapMode.Clamp);
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, image.Width, image.Height), new Vector2(0.5f, 0.5f), image.Width);
            owned.Add(texture);
            owned.Add(sprite);
            return sprite;
        }
    }
}

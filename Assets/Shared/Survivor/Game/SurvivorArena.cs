using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorArena : SurvivorEntity
    {
        public const float WorldExtent = 5000f;

        private const int DefaultSeed = 20261204;

        private SurvivorArenaTheme theme = SurvivorThemes.Grove;
        private int seed = DefaultSeed;
        private SurvivorTerrain terrain;
        private SurvivorFloorCache floor;

        public SurvivorArena()
        {
            Layer = -10;
            terrain = theme.Terrain;
            floor = new SurvivorFloorCache(SurvivorFloor.Create(terrain, seed));
        }

        public SurvivorArenaTheme Theme
        {
            get => theme;
            set
            {
                if (theme == value)
                    return;

                theme = value;
                Rebuild();
            }
        }

        public SurvivorFloor Floor => floor.Floor;

        public static Vector2 ClampInside(Vector2 point, float margin)
        {
            Vector2 bounds = Vector2.One * (WorldExtent - margin);
            return point.Clamp(-bounds, bounds);
        }

        public void Reseed(int value)
        {
            seed = value;
            Rebuild();
        }

        public override void Draw(IUiCanvas canvas)
        {
            SurvivorRect bounds = new(-WorldExtent, -WorldExtent, WorldExtent * 2f, WorldExtent * 2f);
            canvas.Rect(bounds, theme.Floor);
            floor.Draw(canvas, canvas.View);
            canvas.Rect(bounds, theme.Border, false, 4f);
        }

        private void Rebuild()
        {
            if (floor.Floor.Seed == seed && terrain == theme.Terrain)
                return;

            terrain = theme.Terrain;
            floor = new SurvivorFloorCache(SurvivorFloor.Create(terrain, seed));
        }
    }
}

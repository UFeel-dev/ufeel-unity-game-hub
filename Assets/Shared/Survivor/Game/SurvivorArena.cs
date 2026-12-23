using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorArena : SurvivorEntity
    {
        private const float ViewMargin = 64f;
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

        public void Reseed(int value)
        {
            seed = value;
            Rebuild();
        }

        public override void Draw(IUiCanvas canvas)
        {
            SurvivorRect view = canvas.View;
            canvas.Rect(view.Grow(ViewMargin), theme.Floor);
            floor.Draw(canvas, view);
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

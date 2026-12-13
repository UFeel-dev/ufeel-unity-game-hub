using GameHub.Common;

namespace GameHub.Survivor
{
    public class SurvivorArenaTheme
    {
        public SurvivorTerrain Terrain { get; set; }

        public Rgba Floor { get; set; } = SurvivorGroveFloor.Ground;

        public Rgba Border { get; set; } = new(0.28f, 0.42f, 0.35f, 0.7f);

        public Rgba Accent { get; set; } = new(0.3f, 0.65f, 0.52f, 0.36f);
    }
}

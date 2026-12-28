using GameHub.Common;

namespace GameHub.Survivor
{
    public abstract class SurvivorShape
    {
        public abstract void Draw(IUiCanvas canvas, SurvivorEntity owner);
    }
}

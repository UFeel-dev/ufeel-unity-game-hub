namespace GameHub.Survivor
{
    public abstract class SurvivorShape
    {
        public abstract SurvivorShape Clone();

        public abstract void Draw(ISurvivorCanvas canvas, SurvivorEntity owner);
    }
}

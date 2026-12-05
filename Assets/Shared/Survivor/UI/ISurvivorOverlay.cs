namespace GameHub.Survivor
{
    public interface ISurvivorOverlay
    {
        bool Visible { get; set; }

        void Tick(float unscaledDelta);
    }
}

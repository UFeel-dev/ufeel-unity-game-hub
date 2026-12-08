namespace GameHub.Survivor
{
    public interface ISurvivorScreen
    {
        int? Tick(float deltaTime);

        void Close();
    }
}

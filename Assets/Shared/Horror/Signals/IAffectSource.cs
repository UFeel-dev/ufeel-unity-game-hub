namespace GameHub.Horror
{
    public interface IAffectSource
    {
        bool IsSimulated { get; }

        AffectSample Read(float deltaTime);
    }
}

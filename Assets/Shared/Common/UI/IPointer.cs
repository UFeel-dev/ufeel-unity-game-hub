namespace GameHub.Common
{
    public interface IPointer
    {
        bool Moved { get; }

        bool Pressed { get; }

        bool Held { get; }

        float Scroll { get; }
    }
}

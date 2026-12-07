namespace GameHub.Common
{
    public interface IUiChipGrid : IUiNode
    {
        int Count { get; }

        int Selected { get; }

        bool HasFocus { get; set; }

        int? Marked { get; set; }

        TableEvent HandleInput(float deltaTime, IUiPointer mouse);

        void Paint();

        void Tick(float deltaTime);
    }
}

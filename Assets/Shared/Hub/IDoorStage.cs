namespace GameHub.Hub
{
    public interface IDoorStage
    {
        bool IsRotating { get; }

        bool AreStairsHidden { get; }

        bool AreStairsRaised { get; }

        void RotateTo(int door);

        void Lower(int door);

        void Lift(int door);

        void MoveStairs(bool up);

        void Place(int door);

        void UnloadRoom();
    }
}

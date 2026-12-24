using System.Numerics;

namespace GameHub.Maze
{
    public interface IMazeStage
    {
        /// <summary>Gets the position of the player from the centre of the first room, with X to the east and Y to the north.</summary>
        Vector2 PlayerPosition { get; }

        Vector2 ViewDirection { get; }

        /// <summary>Gets where the door shows on the screen, from (0, 0) at the top left to (1, 1).</summary>
        /// <returns>Null when the door is behind the player.</returns>
        Vector2? Project(MazeRoom room, Direction side);

        void ShowCursor();

        void SetWalking(bool walking);

        void Teleport(Vector2 position);

        void Build(MazeMap map);

        void Clear();

        void RefreshMap();

        void ShowKind(MazeRoom room, RoomKind kind);

        void SetProgress(MazeRoom room, Direction side, float progress);

        void SetHint(MazeRoom room, Direction side, bool shown);

        void SetOpen(MazeRoom room, Direction side, bool open);

        void Charge(MazeRoom room, Direction side, float progress);

        void StopCharge();

        void PlayDoorOpened(MazeRoom room, Direction side);

        void PlayDoorClosed(Passage passage);

        void Play(MazeCue cue);
    }
}

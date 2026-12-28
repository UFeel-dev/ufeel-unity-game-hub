using System.Numerics;

namespace GameHub.Maze
{
    public interface IMazeStage
    {
        Vector2 PlayerPosition { get; }

        Vector2 ViewDirection { get; }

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

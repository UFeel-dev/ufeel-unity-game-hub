using System.Numerics;

namespace GameHub.Maze
{
    public sealed class Passage
    {
        public Passage(MazeRoom from, Direction side, MazeEmotion emotion, PassageKind kind)
        {
            From = from;
            Side = side;
            To = from.Next(side);
            Emotion = emotion;
            Kind = kind;
        }

        public MazeRoom From { get; }

        public MazeRoom To { get; }

        public Direction Side { get; }

        public MazeEmotion Emotion { get; internal set; }

        public PassageKind Kind { get; }

        public bool IsOpen { get; private set; }

        public MazeRoom OpenedFrom { get; private set; }

        public bool RelocksBehind => Kind != PassageKind.Open;

        public Vector2 Doorway => (From.Center + To.Center) / 2f;

        public bool CanTraverseFrom(MazeRoom room) => Kind != PassageKind.OneWay || room == From;

        public MazeRoom Other(MazeRoom room) => room == From ? To : From;

        public void Open(MazeRoom room)
        {
            IsOpen = true;
            OpenedFrom = room;
        }

        public void Close() => IsOpen = false;
    }
}

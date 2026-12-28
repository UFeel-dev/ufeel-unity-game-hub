using System;
using System.Collections.Generic;
using System.Numerics;
using UFeel;

namespace GameHub.Maze
{
    public sealed class MazeGrid
    {
        public static readonly Direction[] Directions = { Direction.North, Direction.South, Direction.East, Direction.West };

        private static readonly RoomShape[] Shapes = { RoomShape.Square, RoomShape.Rectangle, RoomShape.Circle, RoomShape.Triangle };

        private readonly MazeRules rules;
        private readonly IReadOnlyList<MazeEmotion> emotions;
        private readonly Random random;
        private readonly Passage?[,,] passages;
        private readonly RoomKind[,] kinds;
        private readonly RoomLayout[,] layouts;
        private readonly List<Passage> all = new();
        private readonly Dictionary<MazeRoom, MazeEmotion> hints = new();
        private int[,] distancesToExit = new int[0, 0];

        private MazeGrid(MazeRules rules, int size, IReadOnlyList<MazeEmotion> emotions, Random random)
        {
            this.rules = rules;
            this.emotions = emotions;
            this.random = random;
            Size = size;
            passages = new Passage?[Size, Size, Directions.Length];
            kinds = new RoomKind[Size, Size];
            layouts = new RoomLayout[Size, Size];
        }

        public int Size { get; }

        public MazeRoom Start { get; private set; }

        public MazeRoom Exit { get; private set; }

        public IReadOnlyList<Passage> Passages => all;

        public static MazeGrid Generate(MazeRules rules, int size, IReadOnlyList<MazeEmotion> emotions, Random random)
        {
            MazeGrid grid = new(rules, size, emotions, random);
            grid.CarveTree();
            grid.Start = grid.RandomRoom();
            grid.Exit = grid.Farthest(grid.Start);
            grid.AddLoops();
            grid.VaryEmotions();
            grid.distancesToExit = grid.DistancesTo(grid.Exit);
            grid.PlaceRooms();
            grid.AssignShapes();
            return grid;
        }

        public RoomLayout LayoutOf(MazeRoom room)
        {
            return layouts[room.X, room.Y];
        }

        public static Direction Opposite(Direction direction)
        {
            return direction switch
            {
                Direction.North => Direction.South,
                Direction.South => Direction.North,
                Direction.East => Direction.West,
                _ => Direction.East,
            };
        }

        public bool IsInside(MazeRoom room)
        {
            return room.X >= 0 && room.X < Size && room.Y >= 0 && room.Y < Size;
        }

        public MazeRoom RoomAt(Vector2 position)
        {
            int x = (int)MathF.Round(position.X / RoomGeometry.Spacing);
            int y = (int)MathF.Round(position.Y / RoomGeometry.Spacing);
            return new MazeRoom(Math.Clamp(x, 0, Size - 1), Math.Clamp(y, 0, Size - 1));
        }

        public Passage? PassageAt(MazeRoom room, Direction direction)
        {
            return passages[room.X, room.Y, (int)direction];
        }

        public RoomKind KindOf(MazeRoom room)
        {
            return kinds[room.X, room.Y];
        }

        public MazeEmotion? HintAt(MazeRoom room) => hints.TryGetValue(room, out MazeEmotion? hint) ? hint : null;

        public List<MazeRoom> PathToExit(MazeRoom room)
        {
            List<MazeRoom> path = new();
            while (room != Exit)
            {
                room = room.Next(DirectionToExit(room));
                path.Add(room);
            }

            return path;
        }

        public Direction DirectionToExit(MazeRoom room)
        {
            int distance = distancesToExit[room.X, room.Y];
            foreach (Direction direction in Directions)
            {
                Passage? passage = PassageAt(room, direction);
                if (passage == null || !passage.CanTraverseFrom(room))
                    continue;

                MazeRoom next = passage.Other(room);
                if (distancesToExit[next.X, next.Y] == distance - 1)
                    return direction;
            }

            throw new InvalidOperationException($"No way to the exit from room {room}.");
        }

        private void Shuffle<T>(List<T> items)
        {
            for (int i = items.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (items[i], items[j]) = (items[j], items[i]);
            }
        }

        private MazeRoom RandomRoom()
        {
            return new MazeRoom(random.Next(Size), random.Next(Size));
        }

        public IEnumerable<MazeRoom> Rooms()
        {
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                    yield return new MazeRoom(x, y);
            }
        }

        private void Connect(MazeRoom from, Direction side, PassageKind kind)
        {
            Passage passage = new(from, side, MazeEmotion.Pick(emotions, random), kind);
            passages[from.X, from.Y, (int)side] = passage;
            passages[passage.To.X, passage.To.Y, (int)Opposite(side)] = passage;
            all.Add(passage);
        }

        private int DegreeOf(MazeRoom room)
        {
            int degree = 0;
            foreach (Direction direction in Directions)
            {
                if (PassageAt(room, direction) != null)
                    degree++;
            }

            return degree;
        }

        private void CarveTree()
        {
            bool[,] visited = new bool[Size, Size];
            Stack<MazeRoom> stack = new();
            List<Direction> open = new(Directions.Length);
            MazeRoom first = RandomRoom();
            visited[first.X, first.Y] = true;
            stack.Push(first);

            while (stack.Count > 0)
            {
                MazeRoom current = stack.Peek();
                open.Clear();
                foreach (Direction direction in Directions)
                {
                    MazeRoom next = current.Next(direction);
                    if (IsInside(next) && !visited[next.X, next.Y])
                        open.Add(direction);
                }

                if (open.Count == 0)
                {
                    stack.Pop();
                    continue;
                }

                Direction side = open[random.Next(open.Count)];
                bool closes = random.NextDouble() < rules.ClosingChance;
                Connect(current, side, closes ? PassageKind.ClosesBehind : PassageKind.Open);
                MazeRoom target = current.Next(side);
                visited[target.X, target.Y] = true;
                stack.Push(target);
            }
        }

        private int[,] DistancesTo(MazeRoom target)
        {
            int[,] distances = new int[Size, Size];
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                    distances[x, y] = -1;
            }

            Queue<MazeRoom> queue = new();
            distances[target.X, target.Y] = 0;
            queue.Enqueue(target);
            while (queue.Count > 0)
            {
                MazeRoom current = queue.Dequeue();
                foreach (Direction direction in Directions)
                {
                    Passage? passage = PassageAt(current, direction);
                    if (passage == null)
                        continue;

                    MazeRoom previous = passage.Other(current);
                    if (distances[previous.X, previous.Y] >= 0 || !passage.CanTraverseFrom(previous))
                        continue;

                    distances[previous.X, previous.Y] = distances[current.X, current.Y] + 1;
                    queue.Enqueue(previous);
                }
            }

            return distances;
        }

        private MazeRoom Farthest(MazeRoom from)
        {
            int[,] distances = DistancesTo(from);
            MazeRoom farthest = from;
            foreach (MazeRoom room in Rooms())
            {
                if (distances[room.X, room.Y] > distances[farthest.X, farthest.Y])
                    farthest = room;
            }

            return farthest;
        }

        private void AddLoops()
        {
            List<(MazeRoom Room, Direction Side)> candidates = new();
            foreach (MazeRoom room in Rooms())
            {
                if (room.X < Size - 1 && PassageAt(room, Direction.East) == null)
                    candidates.Add((room, Direction.East));
                if (room.Y < Size - 1 && PassageAt(room, Direction.North) == null)
                    candidates.Add((room, Direction.North));
            }

            Shuffle(candidates);
            int count = (int)MathF.Round(candidates.Count * rules.LoopRatio);
            for (int i = 0; i < count; i++)
            {
                (MazeRoom room, Direction side) = candidates[i];
                if (random.NextDouble() >= rules.OneWayChance)
                {
                    Connect(room, side, PassageKind.Open);
                    continue;
                }

                if (random.NextDouble() < 0.5f)
                    Connect(room, side, PassageKind.OneWay);
                else
                    Connect(room.Next(side), Opposite(side), PassageKind.OneWay);
            }
        }

        private void VaryEmotions()
        {
            List<Passage> roomPassages = new(Directions.Length);
            foreach (MazeRoom room in Rooms())
            {
                roomPassages.Clear();
                foreach (Direction direction in Directions)
                {
                    Passage? passage = PassageAt(room, direction);
                    if (passage != null)
                        roomPassages.Add(passage);
                }

                if (roomPassages.Count < 2)
                    continue;

                EmotionType first = roomPassages[0].Emotion.Type;
                if (roomPassages.TrueForAll(passage => passage.Emotion.Type == first))
                    roomPassages[random.Next(roomPassages.Count)].Emotion = MazeEmotion.PickExcept(emotions, first, random);
            }
        }

        private void PlaceRooms()
        {
            kinds[Start.X, Start.Y] = RoomKind.Start;
            kinds[Exit.X, Exit.Y] = RoomKind.Exit;

            List<MazeRoom> deadEnds = new();
            foreach (MazeRoom room in Rooms())
            {
                if (kinds[room.X, room.Y] == RoomKind.Normal && DegreeOf(room) == 1)
                    deadEnds.Add(room);
            }

            Shuffle(deadEnds);
            int traps = Math.Min(deadEnds.Count, rules.TrapRooms);
            for (int i = 0; i < traps; i++)
                kinds[deadEnds[i].X, deadEnds[i].Y] = RoomKind.Trap;

            List<MazeRoom> free = new();
            foreach (MazeRoom room in Rooms())
            {
                if (kinds[room.X, room.Y] == RoomKind.Normal)
                    free.Add(room);
            }

            Shuffle(free);
            int hintCount = Math.Min(free.Count, rules.HintRooms);
            int bonusCount = Math.Min(free.Count - hintCount, rules.BonusRooms);
            for (int i = 0; i < hintCount; i++)
            {
                kinds[free[i].X, free[i].Y] = RoomKind.Hint;
                hints[free[i]] = MazeEmotion.Pick(emotions, random);
            }

            for (int i = hintCount; i < hintCount + bonusCount; i++)
                kinds[free[i].X, free[i].Y] = RoomKind.Bonus;
        }

        private void AssignShapes()
        {
            float total = 0f;
            foreach (RoomShape shape in Shapes)
                total += rules.WeightOf(shape);
            if (total <= 0f)
                return;

            List<Direction> closed = new(Directions.Length);
            foreach (MazeRoom room in Rooms())
            {
                RoomShape shape = PickShape(total);
                Direction orientation = Directions[random.Next(Directions.Length)];
                if (shape == RoomShape.Triangle)
                {
                    closed.Clear();
                    foreach (Direction direction in Directions)
                    {
                        if (PassageAt(room, direction) == null)
                            closed.Add(direction);
                    }

                    if (closed.Count == 0)
                        continue;
                    orientation = closed[random.Next(closed.Count)];
                }

                layouts[room.X, room.Y] = new RoomLayout(shape, orientation);
            }
        }

        private RoomShape PickShape(float total)
        {
            double pick = random.NextDouble() * total;
            foreach (RoomShape shape in Shapes)
            {
                pick -= rules.WeightOf(shape);
                if (pick < 0f)
                    return shape;
            }

            return RoomShape.Square;
        }
    }
}

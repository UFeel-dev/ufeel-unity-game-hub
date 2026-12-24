using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.Maze
{
    public sealed class MazeMap
    {
        public static readonly IReadOnlyList<RoomKind> LegendKinds = new[] { RoomKind.Exit, RoomKind.Hint, RoomKind.Bonus, RoomKind.Trap, RoomKind.Start };

        private const float RouteOpacity = 0.45f;

        private static readonly Rgba VisitedColor = UiPalette.TextDim.WithAlpha(0.7f);
        private static readonly Rgba MappedColor = UiPalette.TextFaint.WithAlpha(0.6f);
        private static readonly Rgba GlimpsedColor = UiPalette.TextFaint.WithAlpha(0.3f);

        private readonly RoomSight[,] sights;
        private readonly HashSet<MazeRoom> route = new();

        public MazeMap(MazeGrid grid)
        {
            Grid = grid;
            sights = new RoomSight[grid.Size, grid.Size];
        }

        public MazeGrid Grid { get; }

        public RoomSight SightOf(MazeRoom room) => sights[room.X, room.Y];

        public bool IsKindKnown(MazeRoom room)
        {
            RoomSight sight = SightOf(room);
            return sight >= RoomSight.Mapped || (sight == RoomSight.Glimpsed && Grid.KindOf(room) == RoomKind.Exit);
        }

        public bool IsKnown(Passage passage) => SightOf(passage.From) >= RoomSight.Mapped || SightOf(passage.To) >= RoomSight.Mapped;

        public Rgba ColorOf(MazeRoom room)
        {
            RoomSight sight = SightOf(room);
            if (sight != RoomSight.Visited && route.Contains(room))
                return RoomKindStyle.ColorOf(RoomKind.Hint)!.Value.WithAlpha(RouteOpacity);

            return sight switch
            {
                RoomSight.Visited => VisitedColor,
                RoomSight.Mapped => MappedColor,
                _ => GlimpsedColor,
            };
        }

        public List<RoomKind> KnownKinds()
        {
            HashSet<RoomKind> known = new();
            foreach (MazeRoom room in Grid.Rooms())
            {
                if (IsKindKnown(room))
                    known.Add(Grid.KindOf(room));
            }

            List<RoomKind> kinds = new();
            foreach (RoomKind kind in LegendKinds)
            {
                if (known.Contains(kind))
                    kinds.Add(kind);
            }

            return kinds;
        }

        public void Visit(MazeRoom room)
        {
            Raise(room, RoomSight.Visited);
            foreach (Direction direction in MazeGrid.Directions)
            {
                if (Grid.PassageAt(room, direction) is { } passage)
                    Raise(passage.Other(room), RoomSight.Glimpsed);
            }
        }

        public void ShowRoute(IEnumerable<MazeRoom> rooms)
        {
            foreach (MazeRoom room in rooms)
            {
                Raise(room, RoomSight.Mapped);
                route.Add(room);
            }
        }

        public void Reveal(MazeRoom center, int radius)
        {
            for (int x = center.X - radius; x <= center.X + radius; x++)
            {
                for (int y = center.Y - radius; y <= center.Y + radius; y++)
                {
                    MazeRoom room = new(x, y);
                    if (Grid.IsInside(room))
                        Raise(room, RoomSight.Mapped);
                }
            }
        }

        private void Raise(MazeRoom room, RoomSight sight)
        {
            if (SightOf(room) < sight)
                sights[room.X, room.Y] = sight;
        }
    }
}

using System;
using GameHub.Common;

namespace GameHub.Hub
{
    public sealed class HubDoor
    {
        private const string CategorySeparator = " - ";
        private const string OtherCategory = "Other";

        public HubDoor(int id, int number, string name, Rgba color, bool isInProgress)
        {
            Id = id;
            Number = number;
            Color = color;
            IsInProgress = isInProgress;
            HasRoom = name.Length > 0;
            int separator = name.IndexOf(CategorySeparator, StringComparison.Ordinal);
            Category = separator < 0 ? OtherCategory : name[..separator];
            Room = separator < 0 ? name : name[(separator + CategorySeparator.Length)..];
        }

        public int Id { get; }

        public int Number { get; }

        public string Category { get; }

        public string Room { get; }

        public Rgba Color { get; }

        public bool IsInProgress { get; }

        public bool HasRoom { get; }

        public bool CanEnter => HasRoom && !IsInProgress;

        public string? EnterLabel => IsInProgress ? null : $"Enter {Room}".TrimEnd();

        public string? SkipLabel => CanEnter ? $"Enter {Room} now" : null;
    }
}

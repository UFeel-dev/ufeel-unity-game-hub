using System.Collections.Generic;

namespace GameHub.Hub
{
    public sealed class DoorCategory<TDoor>
    {
        public DoorCategory(string name)
        {
            Name = name;
        }

        public string Name { get; }

        public List<TDoor> Doors { get; } = new();
    }
}

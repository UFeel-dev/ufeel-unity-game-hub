namespace GameHub.Hub
{
    public sealed class DoorSelection
    {
        private readonly IDoorStage stage;
        private int? wanted;
        private int? lowered;
        private bool rotating;

        public DoorSelection(IDoorStage stage)
        {
            this.stage = stage;
        }

        public bool IsReady(int door) => lowered == door && stage.AreStairsRaised;

        public void Select(int door)
        {
            wanted = door;
            rotating = false;
            if (lowered is int old && old != door)
            {
                lowered = null;
                stage.Lift(old);
                stage.UnloadRoom();
                stage.MoveStairs(false);
            }

            Tick();
        }

        public void Tick()
        {
            if (wanted is not int door)
                return;

            if (!rotating)
            {
                if (lowered != door && !stage.AreStairsHidden)
                    return;

                rotating = true;
                stage.RotateTo(door);
                return;
            }

            if (stage.IsRotating)
                return;

            wanted = null;
            lowered = door;
            stage.Lower(door);
            stage.MoveStairs(true);
        }
    }
}

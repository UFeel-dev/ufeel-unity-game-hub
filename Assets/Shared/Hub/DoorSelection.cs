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
            if (Leave(door))
                stage.MoveStairs(false);

            Tick();
        }

        public void Place(int door)
        {
            wanted = null;
            rotating = false;
            Leave(door);
            lowered = door;
            stage.Place(door);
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

        private bool Leave(int door)
        {
            if (lowered is not int old || old == door)
                return false;

            lowered = null;
            stage.Lift(old);
            stage.UnloadRoom();
            return true;
        }
    }
}

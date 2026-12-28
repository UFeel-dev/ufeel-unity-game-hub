namespace GameHub.Common
{
    public sealed class PointerPick
    {
        private readonly float handReach;
        private float reach;

        public PointerPick(float handReach) => this.handReach = handReach;

        public int Index { get; private set; } = -1;

        public void Clear()
        {
            Index = -1;
            reach = HandControl.Point != null ? handReach : 0f;
        }

        public void Offer(int index, float distance)
        {
            if (distance > reach || (Index >= 0 && distance >= reach))
                return;

            Index = index;
            reach = distance;
        }
    }
}

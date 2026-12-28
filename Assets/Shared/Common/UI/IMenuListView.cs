namespace GameHub.Common
{
    public interface IMenuListView
    {
        void Refresh(bool snap);

        bool IsUnder(IPointer mouse);

        float DistanceTo(int row, IPointer mouse);

        (bool Above, bool Below) PointsBeyond(IPointer mouse);
    }
}

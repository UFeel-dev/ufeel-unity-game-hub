namespace GameHub.Common
{
    public interface IMenuList
    {
        int Selected { get; }

        bool AllowBack { get; set; }

        void SetItem(int index, MenuEntry item);

        MenuAction HandleInput(float deltaTime, IPointer mouse);
    }
}

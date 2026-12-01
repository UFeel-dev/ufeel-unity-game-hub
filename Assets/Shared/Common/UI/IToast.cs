namespace GameHub.Common
{
    public interface IToast
    {
        void Show(string message, float seconds);

        void Hide();

        void Tick(float deltaTime);
    }
}

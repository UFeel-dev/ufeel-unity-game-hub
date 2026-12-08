namespace GameHub.Common
{
    public interface IScrim
    {
        void Show(bool visible, float fadeSeconds = 0f);

        void Tick(float deltaTime);
    }
}

using GameHub.Common;

namespace GameHub.Animals
{
    public interface IAnimalsStage
    {
        void SetLevel(int level);

        void SetTime(float seconds);

        void SetScore(int matched);

        void ShowCard(string title, string subtitle, Rgba accent);

        void HideCard();

        void AddAnimal(AnimalType animal);

        void RemoveAnimal();

        void ShowMeter(AnimalType animal);

        void SetMeter(float progress, bool rising);

        void HideMeter();
    }
}

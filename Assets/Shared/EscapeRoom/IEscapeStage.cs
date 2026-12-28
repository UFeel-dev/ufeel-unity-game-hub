using System.Numerics;

namespace GameHub.EscapeRoom
{
    public interface IEscapeStage
    {
        float? DistanceInside { get; }

        Vector2? Project(EscapeStep current);

        void SetClues(EscapeRoomTexts texts);

        void Play(EscapeStep completed);

        void ShutDoor();

        float PlayRadio();
    }
}

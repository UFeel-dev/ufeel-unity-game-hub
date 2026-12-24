using System.Numerics;

namespace GameHub.EscapeRoom
{
    public interface IEscapeStage
    {
        /// <summary>Gets how far past the door the player stands. Null when nobody is in the room.</summary>
        float? DistanceInside { get; }

        /// <summary>Gets where the thing to control shows on the screen, from (0, 0) at the top left to (1, 1).</summary>
        /// <returns>Null when it is behind the player.</returns>
        Vector2? Project(EscapeStep current);

        void SetClues(EscapeRoomTexts texts);

        void Play(EscapeStep completed);

        void ShutDoor();

        /// <summary>Plays the radio once.</summary>
        /// <returns>The seconds it lasts.</returns>
        float PlayRadio();
    }
}

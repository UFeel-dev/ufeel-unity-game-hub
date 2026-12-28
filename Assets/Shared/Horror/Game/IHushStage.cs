using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Horror
{
    public interface IHushStage
    {
        Vector3 PlayerFeet { get; }

        float PlayerYaw { get; }

        Vector3 MonsterFeet { get; }

        bool MonsterSeesPlayer();

        float ClearDistanceAhead(float maxDistance);

        void MovePlayer(Vector3 feet, float yaw);

        /// <summary>Stops the player's movement and look, and hides the lantern until unfrozen.</summary>
        void FreezePlayer(bool frozen);

        /// <summary>Shows the monster there. It stays hidden until the first call.</summary>
        void PlaceMonster(Vector3 feet);

        void DriveMonster(Vector3 target, float speed, float deltaTime);

        void ShowApparition(Vector3 feet, bool visible);

        void PoseMonster(IReadOnlyList<Vector3> pose);

        void PoseApparition(IReadOnlyList<Vector3> pose);

        void MonsterBreath(float volume);

        void RemoveProp(HushProp prop);

        void Play(string cue, float volume = 1f);

        void PlayAt(string cue, Vector3 position, float volume = 1f);

        void Growl(float volume);

        void Blackout(float seconds);

        void PowerOn();
    }
}

using System.Numerics;
using GameHub.Horror;

namespace GameHub.Shared.Tests;

public sealed class FakeHushStage : IHushStage
{
    public Vector3 PlayerFeet { get; set; } = HushLevel.House.Spawn;

    public float Yaw { get; set; }

    public float PlayerYaw => Yaw;

    public Vector3 MonsterFeet { get; set; }

    public bool Sees { get; set; }

    public float ClearDistance { get; set; } = float.PositiveInfinity;

    public bool Frozen { get; private set; }

    public bool Powered { get; private set; }

    public bool ApparitionPosed { get; private set; }

    public bool ApparitionShown { get; private set; }

    public Vector3 ApparitionFeet { get; private set; }

    public int Poses { get; private set; }

    public int Growls { get; private set; }

    public int Blackouts { get; private set; }

    public float Breath { get; private set; }

    public Vector3 LastTarget { get; private set; }

    public float LastSpeed { get; private set; } = -1f;

    public int Sounds => Placed.Count;

    public List<(string Cue, Vector3 Position)> Placed { get; } = new();

    public List<string> Played { get; } = new();

    public List<HushProp> Removed { get; } = new();

    public void StandBefore(HushProp prop)
    {
        Vector3 front = HushLevel.Rotate(Vector3.UnitZ, prop.Yaw);
        PlayerFeet = new Vector3(prop.Position.X, 0f, prop.Position.Z) + front;
        Yaw = prop.Yaw;
    }

    public bool MonsterSeesPlayer() => Sees;

    public float ClearDistanceAhead(float maxDistance) => MathF.Min(maxDistance, ClearDistance);

    public void MovePlayer(Vector3 feet, float yaw)
    {
        PlayerFeet = feet;
        Yaw = yaw;
    }

    public void FreezePlayer(bool frozen) => Frozen = frozen;

    public void PlaceMonster(Vector3 feet) => MonsterFeet = feet;

    public void DriveMonster(Vector3 target, float speed, float deltaTime)
    {
        LastTarget = target;
        LastSpeed = speed;
    }

    public void ShowApparition(Vector3 feet, bool visible)
    {
        ApparitionFeet = feet;
        ApparitionShown = visible;
    }

    public void PoseMonster(IReadOnlyList<Vector3> pose) => Poses++;

    public void PoseApparition(IReadOnlyList<Vector3> pose) => ApparitionPosed = true;

    public void MonsterBreath(float volume) => Breath = volume;

    public void RemoveProp(HushProp prop) => Removed.Add(prop);

    public void Play(string cue, float volume = 1f) => Played.Add(cue);

    public void PlayAt(string cue, Vector3 position, float volume = 1f) => Placed.Add((cue, position));

    public void Growl(float volume) => Growls++;

    public void Blackout(float seconds) => Blackouts++;

    public void PowerOn() => Powered = true;
}

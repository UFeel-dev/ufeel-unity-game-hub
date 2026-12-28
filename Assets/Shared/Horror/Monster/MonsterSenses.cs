using System.Numerics;

namespace GameHub.Horror
{
    public readonly struct MonsterSenses
    {
        public MonsterSenses(Vector3 monster, Vector3 player, bool canSeePlayer, bool playerConcealed, float hearingRadius)
        {
            Monster = monster;
            Player = player;
            CanSeePlayer = canSeePlayer;
            PlayerConcealed = playerConcealed;
            HearingRadius = hearingRadius;
        }

        public Vector3 Monster { get; }

        public Vector3 Player { get; }

        public bool CanSeePlayer { get; }

        public bool PlayerConcealed { get; }

        public float HearingRadius { get; }
    }
}

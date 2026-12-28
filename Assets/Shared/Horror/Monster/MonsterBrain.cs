using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Horror
{
    public sealed class MonsterBrain
    {
        public const float SightRange = 12f;
        public const float CatchDistance = 1.4f;
        public const float ArriveDistance = 0.8f;
        public const float RoamSpeed = 1.3f;
        public const float InvestigateSpeed = 2.4f;
        public const float SlowestChase = 3.6f;
        public const float FastestChase = 5.4f;
        public const float LoseTime = 3f;
        public const float SearchTime = 6f;
        public const float RetreatTime = 12f;

        private readonly Vector3[] roamPoints;
        private readonly Random random;
        private Vector3 lastKnown;
        private float lostTime;

        public MonsterBrain(IReadOnlyList<Vector3> roamPoints, Random random)
        {
            if (roamPoints.Count == 0)
                throw new ArgumentException("needs at least one roam point", nameof(roamPoints));

            this.roamPoints = new Vector3[roamPoints.Count];
            for (int i = 0; i < roamPoints.Count; i++)
                this.roamPoints[i] = roamPoints[i];
            this.random = random;
            Target = this.roamPoints[0];
        }

        public MonsterState State { get; private set; } = MonsterState.Dormant;

        public float StateTime { get; private set; }

        public Vector3 Target { get; private set; }

        public float Speed { get; private set; }

        public bool IsAwake => State != MonsterState.Dormant;

        public static float FlatDistance(Vector3 from, Vector3 to) => Vector2.Distance(new Vector2(from.X, from.Z), new Vector2(to.X, to.Z));

        public void Wake()
        {
            if (State != MonsterState.Dormant)
                return;

            Enter(MonsterState.Roam);
            Target = roamPoints[random.Next(roamPoints.Length)];
        }

        public void Alert(Vector3 position)
        {
            if (State is MonsterState.Dormant or MonsterState.Retreat or MonsterState.Chase)
                return;

            lastKnown = position;
            Enter(MonsterState.Investigate);
        }

        public void Retreat(Vector3 awayFrom)
        {
            if (State == MonsterState.Dormant)
                return;

            Vector3 farthest = roamPoints[0];
            foreach (Vector3 point in roamPoints)
            {
                if (FlatDistance(point, awayFrom) > FlatDistance(farthest, awayFrom))
                    farthest = point;
            }

            Target = farthest;
            Enter(MonsterState.Retreat);
        }

        /// <summary>Returns true when the monster catches the player.</summary>
        public bool Update(in MonsterSenses senses, float aggression, float deltaTime)
        {
            StateTime += deltaTime;
            if (State == MonsterState.Dormant)
            {
                Speed = 0f;
                return false;
            }

            float distance = FlatDistance(senses.Monster, senses.Player);
            if (State != MonsterState.Retreat && !senses.PlayerConcealed && distance <= CatchDistance)
            {
                Retreat(senses.Player);
                Speed = InvestigateSpeed;
                return true;
            }

            Perceive(senses, distance, deltaTime);
            Act(senses.Monster);
            Speed = State switch
            {
                MonsterState.Roam => RoamSpeed,
                MonsterState.Investigate or MonsterState.Retreat => InvestigateSpeed,
                MonsterState.Chase => SlowestChase + ((FastestChase - SlowestChase) * Math.Clamp(aggression, 0f, 1f)),
                _ => 0f,
            };
            return false;
        }

        private void Perceive(in MonsterSenses senses, float distance, float deltaTime)
        {
            if (State == MonsterState.Retreat)
                return;

            bool seen = senses.CanSeePlayer && !senses.PlayerConcealed && distance <= SightRange;
            bool heard = !senses.PlayerConcealed && distance <= senses.HearingRadius;
            if (seen || heard)
                lastKnown = senses.Player;

            if (seen)
            {
                lostTime = 0f;
                if (State != MonsterState.Chase)
                    Enter(MonsterState.Chase);
            }
            else if (State == MonsterState.Chase)
            {
                lostTime = heard ? 0f : lostTime + deltaTime;
                if (lostTime >= LoseTime)
                    Enter(MonsterState.Investigate);
            }
            else if (heard && State != MonsterState.Investigate)
            {
                Enter(MonsterState.Investigate);
            }
        }

        private void Act(Vector3 monster)
        {
            switch (State)
            {
                case MonsterState.Roam when FlatDistance(monster, Target) <= ArriveDistance:
                    Target = roamPoints[random.Next(roamPoints.Length)];
                    break;
                case MonsterState.Investigate:
                    Target = lastKnown;
                    if (FlatDistance(monster, Target) <= ArriveDistance)
                        Enter(MonsterState.Search);
                    break;
                case MonsterState.Search:
                    Target = monster;
                    if (StateTime >= SearchTime)
                    {
                        Enter(MonsterState.Roam);
                        Target = roamPoints[random.Next(roamPoints.Length)];
                    }

                    break;
                case MonsterState.Chase:
                    Target = lastKnown;
                    break;
                case MonsterState.Retreat when StateTime >= RetreatTime:
                    Enter(MonsterState.Roam);
                    break;
            }
        }

        private void Enter(MonsterState state)
        {
            State = state;
            StateTime = 0f;
            lostTime = 0f;
        }
    }
}

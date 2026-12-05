using System;
using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorStatusEffects
    {
        private readonly List<ActiveStatus> active = new();

        public float MoveSpeedMultiplier
        {
            get
            {
                float multiplier = 1f;
                foreach (ActiveStatus status in active)
                    multiplier *= status.Status.MoveSpeedMultiplier;

                return multiplier;
            }
        }

        public float DamageTakenMultiplier
        {
            get
            {
                float multiplier = 1f;
                foreach (ActiveStatus status in active)
                    multiplier *= status.Status.DamageTakenMultiplier;

                return multiplier;
            }
        }

        public int ArmorReduction
        {
            get
            {
                int reduction = 0;
                foreach (ActiveStatus status in active)
                    reduction += status.Status.ArmorReduction;

                return reduction;
            }
        }

        public bool BlocksRegeneration => active.Exists(status => status.Status.BlocksRegeneration);

        public bool BlocksAttacks => active.Exists(status => status.Status.BlocksAttacks);

        public SurvivorEnemyTarget? TargetOverride
        {
            get
            {
                SurvivorEnemyTarget? target = null;
                foreach (ActiveStatus status in active)
                {
                    SurvivorEnemyTarget? statusTarget = status.Status.TargetOverride;
                    if (statusTarget == SurvivorEnemyTarget.Player)
                        return statusTarget;

                    target ??= statusTarget;
                }

                return target;
            }
        }

        public Rgba? Tint => active.Count == 0 ? null : active[^1].Status.Tint;

        public void Apply(SurvivorStatus status, float durationScale, float damageMultiplier, string? source, bool canFreeze)
        {
            float duration = status.Duration * durationScale;
            ActiveStatus? current = active.Find(candidate => candidate.Status == status);
            if (current == null)
            {
                current = new ActiveStatus(status, duration, damageMultiplier, source);
                active.Add(current);
            }
            else
            {
                current.Remaining = Math.Max(current.Remaining, duration);
                current.Stacks = Math.Min(status.MaxStacks, current.Stacks + 1);
                current.DamageMultiplier = Math.Max(current.DamageMultiplier, damageMultiplier);
                current.Source = source ?? current.Source;
            }

            if (canFreeze && status.FreezeAtStacks > 0 && current.Stacks >= status.FreezeAtStacks && status.FreezeStatus != null)
            {
                active.Remove(current);
                Apply(status.FreezeStatus, durationScale, damageMultiplier, source, false);
            }
        }

        public void Tick(SurvivorEnemyBase target, float deltaTime)
        {
            for (int i = active.Count - 1; i >= 0; i--)
            {
                ActiveStatus status = active[i];
                if (status.Status.TickInterval > 0f)
                {
                    status.TickTimer -= deltaTime;
                    if (status.TickTimer <= 0f)
                    {
                        status.TickTimer += status.Status.TickInterval;
                        status.Status.OnTick(target, status.Stacks, status.DamageMultiplier, status.Source);
                    }
                }

                status.Remaining -= deltaTime;
                if (status.Remaining <= 0f)
                    active.RemoveAt(i);
            }
        }

        private sealed class ActiveStatus
        {
            public ActiveStatus(SurvivorStatus status, float duration, float damageMultiplier, string? source)
            {
                Status = status;
                Remaining = duration;
                TickTimer = status.TickInterval;
                DamageMultiplier = damageMultiplier;
                Source = source;
            }

            public SurvivorStatus Status { get; }

            public float Remaining { get; set; }

            public int Stacks { get; set; } = 1;

            public float DamageMultiplier { get; set; }

            public string? Source { get; set; }

            public float TickTimer { get; set; }
        }
    }
}

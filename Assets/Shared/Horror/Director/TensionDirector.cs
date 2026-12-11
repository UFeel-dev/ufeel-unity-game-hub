using System;

namespace GameHub.Horror
{
    public sealed class TensionDirector
    {
        public const float BuildTime = 75f;
        public const float PeakTime = 25f;
        public const float ReliefTime = 30f;
        public const float ReliefOverrun = 30f;
        public const float ReliefExitArousal = 0.5f;
        public const float BuildStartTension = 0.25f;
        public const float BuildEndTension = 0.75f;
        public const float PeakTension = 0.85f;
        public const float ReliefTension = 0.15f;
        public const float ScareMargin = 0.15f;
        public const float FirstScareDelay = 15f;
        public const float BuildScareCooldown = 20f;
        public const float PeakScareCooldown = 12f;
        public const float PanicLimit = 8f;
        public const float BuildAggression = 0.8f;
        public const float ReliefAggression = 0.35f;
        public const float AmusedAggression = 0.3f;

        private float panicTime;

        public TensionPhase Phase { get; private set; } = TensionPhase.Build;

        public float PhaseTime { get; private set; }

        public float TargetTension { get; private set; } = BuildStartTension;

        public float Aggression { get; private set; }

        public float ScareCooldown { get; private set; } = FirstScareDelay;

        /// <summary>Returns true when a scare is due.</summary>
        public bool Update(in AffectState affect, float deltaTime)
        {
            PhaseTime += deltaTime;
            ScareCooldown = MathF.Max(0f, ScareCooldown - deltaTime);
            panicTime = affect.Mood == AffectMood.Panicked ? panicTime + deltaTime : 0f;

            if (Phase != TensionPhase.Relief && panicTime >= PanicLimit)
                Enter(TensionPhase.Relief);
            else
                Advance(affect.Arousal);

            TargetTension = Phase switch
            {
                TensionPhase.Build => HorrorMath.Lerp(BuildStartTension, BuildEndTension, HorrorMath.Clamp01(PhaseTime / BuildTime)),
                TensionPhase.Peak => PeakTension,
                _ => ReliefTension,
            };
            float phaseAggression = Phase switch
            {
                TensionPhase.Build => BuildAggression,
                TensionPhase.Peak => 1f,
                _ => ReliefAggression,
            };
            bool amused = affect.Mood == AffectMood.Amused;
            Aggression = HorrorMath.Clamp01((affect.Arousal * phaseAggression) + (amused ? AmusedAggression : 0f));

            if (Phase == TensionPhase.Relief || ScareCooldown > 0f)
                return false;

            bool underTarget = affect.Arousal < TargetTension - ScareMargin || affect.Mood == AffectMood.Bored || amused;
            if (!underTarget)
                return false;

            ScareCooldown = Phase == TensionPhase.Peak ? PeakScareCooldown : BuildScareCooldown;
            return true;
        }

        public void ForceRelief() => Enter(TensionPhase.Relief);

        private void Advance(float arousal)
        {
            switch (Phase)
            {
                case TensionPhase.Build when PhaseTime >= BuildTime:
                    Enter(TensionPhase.Peak);
                    break;
                case TensionPhase.Peak when PhaseTime >= PeakTime:
                    Enter(TensionPhase.Relief);
                    break;
                case TensionPhase.Relief when PhaseTime >= ReliefTime && (arousal <= ReliefExitArousal || PhaseTime >= ReliefTime + ReliefOverrun):
                    Enter(TensionPhase.Build);
                    ScareCooldown = MathF.Max(ScareCooldown, FirstScareDelay);
                    break;
            }
        }

        private void Enter(TensionPhase phase)
        {
            Phase = phase;
            PhaseTime = 0f;
            panicTime = 0f;
        }
    }
}

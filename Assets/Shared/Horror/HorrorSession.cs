using System;
using System.Collections.Generic;

namespace GameHub.Horror
{
    public sealed class HorrorSession
    {
        public const float PrologueTime = 60f;
        public const int FuseCount = 3;
        public const float HideTime = 25f;

        public HorrorSession(IAffectSource source, Random random, IReadOnlyList<ScareKind> scareKinds)
        {
            Source = source;
            Affect = new AffectModel(Baseline, FaceBaseline);
            Scares = new ScareSelector(random, scareKinds);
            Scares.SetAvailable(ScareKind.Chase, false);
            Baseline.BeginCapture();
        }

        public event Action<ScareKind>? ScareRequested;

        public event Action<ScareResult>? ScareMeasured;

        public IAffectSource Source { get; set; }

        public HeartBaseline Baseline { get; } = new();

        public FaceBaseline FaceBaseline { get; } = new();

        public AffectModel Affect { get; }

        public TensionDirector Director { get; } = new();

        public ScareSelector Scares { get; }

        public AffectTimeline Timeline { get; } = new();

        public BreathingGuide Breathing { get; } = new();

        public HorrorStage Stage { get; private set; }

        public float Time { get; private set; }

        public float StageTime { get; private set; }

        public int Fuses { get; private set; }

        public int TimesCaught { get; private set; }

        public int TimesStartled { get; private set; }

        public MeditationSession? Hiding { get; private set; }

        public bool IsConcealed => Hiding is { IsExposed: false };

        public AffectSample Sample { get; private set; } = AffectSample.Empty;

        public AffectState State => Affect.State;

        public HorrorAtmosphere Atmosphere { get; private set; }

        public bool IsPlaying => Stage is HorrorStage.Explore or HorrorStage.Hunt or HorrorStage.Escape;

        public static string ScareLabel(ScareKind kind)
        {
            return kind switch
            {
                ScareKind.Sound => "Noise",
                ScareKind.Lights => "Lights out",
                ScareKind.Apparition => "Apparition",
                _ => "Chase",
            };
        }

        public void Tick(float deltaTime)
        {
            Time += deltaTime;
            StageTime += deltaTime;
            Sample = Source.Read(deltaTime);

            if (Stage == HorrorStage.Prologue)
            {
                Baseline.Observe(Sample.Bpm, deltaTime);
                if (AffectModel.Lighting(Sample.CameraBrightness) >= 1f)
                    FaceBaseline.Observe(Sample.Face, deltaTime);
                Breathing.Tick(deltaTime);
                if (StageTime >= PrologueTime)
                    EndPrologue();
            }

            AffectState state = Affect.Update(Sample, deltaTime);
            Timeline.Record(Time, Affect.Bpm, state);
            if (IsPlaying && state.Startled)
                TimesStartled++;
            Hiding?.Update(state, Sample.EyesClosed, deltaTime);

            if (Scares.Observe(state.Fear, deltaTime) is ScareResult measured)
                ScareMeasured?.Invoke(measured);
            if (IsPlaying && Hiding == null)
                Direct(state, deltaTime);

            float bpm = Affect.Bpm ?? Baseline.RestingBpm;
            Atmosphere = Stage == HorrorStage.Prologue ? AtmosphereMapper.Calibration(bpm) : AtmosphereMapper.Compose(state, Director.Aggression, bpm);
        }

        public void EndPrologue()
        {
            if (Stage != HorrorStage.Prologue)
                return;

            Baseline.FinishCapture();
            Enter(HorrorStage.Explore);
        }

        public void CollectFuse()
        {
            if (Fuses >= FuseCount || Stage == HorrorStage.Ended)
                return;

            EndPrologue();
            Fuses++;
            Timeline.Mark(Time, $"Fuse {Fuses}");
            if (Stage == HorrorStage.Explore)
            {
                Enter(HorrorStage.Hunt);
                Scares.SetAvailable(ScareKind.Chase, true);
            }
        }

        public bool RestorePower()
        {
            if (Fuses < FuseCount || Stage != HorrorStage.Hunt)
                return false;

            Enter(HorrorStage.Escape);
            Timeline.Mark(Time, "Power");
            return true;
        }

        public void Escape()
        {
            if (Stage != HorrorStage.Escape)
                return;

            EndHiding();
            Enter(HorrorStage.Ended);
        }

        public void BeginHiding()
        {
            if (Hiding != null)
                return;

            Hiding = new MeditationSession(HideTime, true);
            Timeline.Mark(Time, "Hiding");
        }

        public void EndHiding() => Hiding = null;

        public void MarkCaught()
        {
            TimesCaught++;
            EndHiding();
            Director.ForceRelief();
            Timeline.Mark(Time, "Caught");
        }

        public void ForceScare(ScareKind kind)
        {
            if (Stage == HorrorStage.Ended)
                return;

            if (Scares.Fired(kind, State.Fear) is ScareResult previous)
                ScareMeasured?.Invoke(previous);

            Timeline.Mark(Time, ScareLabel(kind));
            ScareRequested?.Invoke(kind);
        }

        private void Direct(in AffectState state, float deltaTime)
        {
            if (Director.Update(state, deltaTime) && Scares.Choose() is ScareKind kind)
                ForceScare(kind);
        }

        private void Enter(HorrorStage stage)
        {
            Stage = stage;
            StageTime = 0f;
        }
    }
}

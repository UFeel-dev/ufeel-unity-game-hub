using System;
using GameHub.Common;

namespace GameHub.Horror
{
    public sealed class HushPreview
    {
        public const string Argument = "--horror-preview=";

        private const float Duration = 300f;
        private const float Resting = 68f;

        private static readonly (float Time, float Rise, string Label)[] Scares =
        {
            (70f, 12f, "Noise"),
            (160f, 52f, "Lights out"),
            (245f, 30f, "Apparition"),
            (275f, 40f, "Chase"),
        };

        private readonly string screen;
        private readonly MeditationSession hiding = new(20f, true);

        public HushPreview(string screen)
        {
            this.screen = screen;
        }

        public void Show(HushHud hud, HushBreathingView breathing, HushHidingView hidingView, HushEndScreen end, float deltaTime)
        {
            switch (screen)
            {
                case "end":
                    if (!end.IsShown)
                        end.Show(Timeline(), Resting, Duration, 0.34f, 4, 1, "Lights out");
                    return;
                case "hiding":
                    hiding.Update(new AffectState(0.45f, 0f, 0f, 1f, AffectMood.Uneasy, 0.45f, null, 0f), false, deltaTime);
                    breathing.Update(true, hiding.Guide, deltaTime);
                    hidingView.Update(hiding, false, deltaTime);
                    hud.Show(HorrorStage.Hunt, 2, string.Empty, new HushPrompt("Close your eyes", "Leave", true), "E", deltaTime);
                    return;
                case "fuse-box":
                    hud.Show(HorrorStage.Hunt, HorrorSession.FuseCount, "Fuse box", new HushPrompt(string.Empty, "Power on", true), "E", deltaTime);
                    return;
                default:
                    hud.Show(HorrorStage.Explore, 1, string.Empty, new HushPrompt(string.Empty, "Take", true), "E", deltaTime);
                    return;
            }
        }

        private static AffectTimeline Timeline()
        {
            AffectTimeline timeline = new();
            Random random = new(4);
            for (float time = 0f; time <= Duration; time += AffectTimeline.SampleInterval)
            {
                float bpm = Resting + ((float)random.NextDouble() * 5f) - 2.5f;
                foreach ((float at, float rise, _) in Scares)
                {
                    if (time >= at)
                        bpm += rise * MathF.Exp(-(time - at) / 14f);
                }

                float arousal = Math.Clamp((bpm - Resting) / 50f, 0f, 1f);
                AffectMood mood = arousal switch
                {
                    > 0.8f => AffectMood.Panicked,
                    > 0.5f => AffectMood.Afraid,
                    > 0.2f => AffectMood.Uneasy,
                    _ => AffectMood.Calm,
                };
                timeline.Record(time, bpm, new AffectState(arousal, 0f, 0f, 1f, mood, arousal, null, 0f));
            }

            foreach ((float at, _, string label) in Scares)
                timeline.Mark(at, label);

            return timeline;
        }
    }
}

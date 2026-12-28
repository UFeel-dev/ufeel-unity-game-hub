using System;
using System.Collections.Generic;
using System.Globalization;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Horror
{
    public sealed class HushDebugView
    {
        private const float RefreshInterval = 0.1f;
        private const float Padding = 20f;
        private const float TrackWidth = 260f;
        private const float SectionGap = 10f;
        private const float HeadingHeight = 26f;
        private const float RightColumn = 720f;
        private const float PanelWidth = 1150f;
        private const float MaxHeart = 50f;
        private const float MinHeart = 10f;
        private const float MonsterRange = 16f;

        private readonly IUiLayer layer;
        private readonly IUiNode root;
        private readonly IUiText header;
        private readonly IUiText legend;
        private readonly HushAffectPlane plane;
        private readonly HushDebugMeter heart;
        private readonly HushDebugMeter stress;
        private readonly HushDebugMeter fear;
        private readonly HushDebugMeter surprise;
        private readonly HushDebugMeter happy;
        private readonly HushDebugMeter face;
        private readonly HushDebugMeter eyes;
        private readonly HushDebugMeter arousal;
        private readonly HushDebugMeter valence;
        private readonly HushDebugMeter startle;
        private readonly HushDebugMeter phase;
        private readonly HushDebugMeter aggression;
        private readonly HushDebugMeter nextScare;
        private readonly HushDebugMeter monster;
        private readonly HushDebugMeter dread;
        private readonly HushDebugMeter hiding;
        private readonly Dictionary<ScareKind, HushDebugMeter> scares = new();
        private readonly IUiText lastScare;
        private float sinceRefresh = RefreshInterval;
        private float y;

        public HushDebugView(IUiLayers layers)
        {
            layer = layers.Layer("HushDebug", UiLayerOrder.Overlay);
            root = layer.Rounded(new UiRect(24f, 24f, PanelWidth, 10f), new Rgba(UiPalette.Backdrop, 0.88f), 14f);
            y = Padding;
            header = layer.Text(new UiRect(Padding, y, PanelWidth - (2f * Padding), 34f), UiType.Heading * 0.8f, true, TextAlign.Left, UiPalette.Text, root);
            y += 44f;

            float top = y;
            Heading("Player", Padding);
            heart = Meter("Heart");
            stress = Meter("Stress");
            fear = Meter("Fear");
            surprise = Meter("Surprise");
            happy = Meter("Happy");
            face = Meter("Face arousal");
            eyes = Meter("Eyes");
            Heading("Affect", Padding);
            arousal = Meter("Arousal");
            valence = Meter("Valence", true);
            startle = Meter("Startle");
            Heading("Director", Padding);
            phase = Meter("Phase");
            aggression = Meter("Aggression");
            nextScare = Meter("Next scare");
            Heading("Monster", Padding);
            monster = Meter("Distance");
            dread = Meter("Dread");
            hiding = Meter("Hiding");
            float bottom = y;

            y = top;
            Heading("Arousal / valence", RightColumn);
            plane = new HushAffectPlane(layer, new UiRect(RightColumn, y, 400f, 240f), root);
            y += 250f;
            Heading("Scare effect", RightColumn);
            ScareKind[] kinds = { ScareKind.Sound, ScareKind.Lights, ScareKind.Apparition, ScareKind.Chase };
            for (int i = 0; i < kinds.Length; i++)
            {
                scares[kinds[i]] = new HushDebugMeter(layer, root, RightColumn, y, 110f, HorrorSession.ScareLabel(kinds[i]));
                y += HushDebugMeter.Height;
            }

            lastScare = layer.Text(new UiRect(RightColumn, y + 4f, 400f, 28f), UiType.Small, false, TextAlign.Left, UiPalette.TextDim, root);

            y = bottom + SectionGap;
            legend = layer.Text(new UiRect(Padding, y, PanelWidth - (2f * Padding), 28f), UiType.Small, false, TextAlign.Left, UiPalette.TextDim, root);
            y += 30f;
            root.Rect = new UiRect(24f, 24f, PanelWidth, y + Padding);
            root.Visible = false;
        }

        public bool IsOpen => root.Visible;

        public void Toggle() => root.Visible = !root.Visible;

        public void Hide() => root.Visible = false;

        public void Measured(ScareResult result)
        {
            lastScare.Text = string.Format(CultureInfo.InvariantCulture, "Last: {0} {1:+0.00;-0.00}", HorrorSession.ScareLabel(result.Kind), result.Effect);
        }

        public void Update(HushDebugTools tools, float deltaTime)
        {
            if (!IsOpen)
                return;

            HushGame game = tools.Game;
            HorrorSession session = game.Session;
            plane.Push(session.State, deltaTime);
            sinceRefresh += deltaTime;
            if (sinceRefresh < RefreshInterval)
                return;

            sinceRefresh = 0f;
            header.Text = string.Format(CultureInfo.InvariantCulture, "{0}   {1} {2:0} s", session.Source.IsSimulated ? $"SIMULATED {tools.MoodName}" : "LIVE", session.Stage, session.StageTime);
            if (game.Unseen)
                header.Text += "   UNSEEN";
            legend.Text = tools.KeyLegend(HubServices.Keys);
            header.Color = session.Source.IsSimulated ? UiPalette.Warning : UiPalette.Accent;
            ShowPlayer(session);
            ShowAffect(session);
            ShowDirector(session);
            ShowMonster(game);
            foreach ((ScareKind kind, HushDebugMeter meter) in scares)
            {
                bool available = session.Scares.IsAvailable(kind);
                meter.Set(session.Scares.Effect(kind), string.Format(CultureInfo.InvariantCulture, "{0:0.00} x{1}{2}", session.Scares.Effect(kind), session.Scares.Uses(kind), available ? string.Empty : " off"), available ? UiPalette.Accent : UiPalette.TextFaint);
            }
        }

        public void Close() => layer.Close();

        private static string Format(string format, params object?[] values) => string.Format(CultureInfo.InvariantCulture, format, values);

        private static float PhaseLength(TensionPhase phase)
        {
            return phase switch
            {
                TensionPhase.Build => TensionDirector.BuildTime,
                TensionPhase.Peak => TensionDirector.PeakTime,
                _ => TensionDirector.ReliefTime,
            };
        }

        private HushDebugMeter Meter(string label, bool centered = false)
        {
            HushDebugMeter meter = new(layer, root, Padding, y, TrackWidth, label, centered);
            y += HushDebugMeter.Height;
            return meter;
        }

        private void Heading(string text, float x)
        {
            IUiText heading = layer.Text(new UiRect(x, y + 4f, 400f, HeadingHeight), UiType.Tiny, true, TextAlign.Left, UiPalette.TextFaint, root);
            heading.Text = text.ToUpperInvariant();
            y += HeadingHeight + 4f;
        }

        private void ShowPlayer(HorrorSession session)
        {
            AffectSample sample = session.Sample;
            float rest = session.Baseline.RestingBpm;
            float low = rest - MinHeart;
            float high = rest + MaxHeart;
            string restText = session.Baseline.IsCaptured ? Format("rest {0:0}", rest) : Format("rest {0:0}?", rest);
            if (session.Affect.Bpm is float bpm)
                heart.Set(HorrorMath.InverseLerp(low, high, bpm), Format("{0:0} bpm  {1}", bpm, restText), HushColors.Mood(session.State.Mood), HorrorMath.InverseLerp(low, high, rest));
            else
                heart.Set(null, Format("no signal  {0}", restText), UiPalette.Danger);

            stress.Set(session.Affect.Stress, session.Affect.Stress is float level ? Format("{0:0.00}", level) : "no HRV", UiPalette.Warning);
            FaceReading? reading = sample.Face;
            face.Set(session.State.FaceArousal, session.State.FaceArousal is float faceLevel ? Format("{0:0.00}  rest {1:+0.00;-0.00}", faceLevel, session.FaceBaseline.RestingArousal) : "no face", UiPalette.Accent);
            fear.Set(reading?.Fearful, reading is FaceReading f1 ? Format("{0:0.00}", f1.Fearful) : "no face", HushColors.Afraid);
            surprise.Set(reading?.Surprised, reading is FaceReading f2 ? Format("{0:0.00}", f2.Surprised) : "no face", UiPalette.Warning);
            happy.Set(reading?.Happy, reading is FaceReading f3 ? Format("{0:0.00}", f3.Happy) : "no face", HushColors.Amused);
            eyes.Set(sample.EyesClosed ? 1f : 0f, sample.EyesClosed ? "closed" : "open", UiPalette.Accent);
        }

        private void ShowAffect(HorrorSession session)
        {
            AffectState state = session.State;
            arousal.Set(state.Arousal, Format("{0:0.00}  {1}", state.Arousal, state.Mood), HushColors.Mood(state.Mood), session.IsPlaying ? session.Director.TargetTension : null);
            valence.Set(state.Valence, Format("{0:+0.00;-0.00}", state.Valence), state.Valence >= 0f ? HushColors.Amused : HushColors.Afraid);
            startle.Set(state.Startle, Format("{0:0.00} x{1}", state.Startle, session.TimesStartled), UiPalette.Warning, AffectModel.StartleLevel);
        }

        private void ShowDirector(HorrorSession session)
        {
            TensionDirector director = session.Director;
            if (!session.IsPlaying)
            {
                phase.Set(null, "waiting", UiPalette.TextFaint);
                aggression.Set(null, "-", UiPalette.TextFaint);
                nextScare.Set(null, "-", UiPalette.TextFaint);
                return;
            }

            phase.Set(director.PhaseTime / PhaseLength(director.Phase), Format("{0} {1:0} s", director.Phase, director.PhaseTime), UiPalette.Accent);
            aggression.Set(director.Aggression, Format("{0:0.00}", director.Aggression), UiPalette.Danger);
            float wait = MathF.Max(0f, director.ScareCooldown);
            nextScare.Set(1f - HorrorMath.Clamp01(wait / TensionDirector.BuildScareCooldown), wait > 0f ? Format("in {0:0} s", wait) : "ready", UiPalette.Warning);
        }

        private void ShowMonster(HushGame game)
        {
            if (!game.Brain.IsAwake)
            {
                monster.Set(null, "asleep", UiPalette.TextFaint);
                dread.Set(0f, "0.00", UiPalette.Danger);
            }
            else
            {
                float distance = game.MonsterDistance;
                float hearing = game.Session.Atmosphere.HearingRadius;
                bool hears = distance <= hearing && !game.Session.IsConcealed;
                string senses = game.MonsterSees ? "sees you" : string.Empty;
                if (senses.Length == 0 && hears)
                    senses = "hears you";
                string frozen = game.MonsterFrozen ? " FROZEN" : string.Empty;
                monster.Set(distance / MonsterRange, Format("{0:0.0} m  {1}{2}  {3}", distance, game.Brain.State, frozen, senses), hears || game.MonsterSees ? UiPalette.Danger : UiPalette.Accent, hearing / MonsterRange);
                dread.Set(game.Dread, Format("{0:0.00}", game.Dread), UiPalette.Danger);
            }

            if (game.Session.Hiding is MeditationSession session)
                hiding.Set(session.Progress, Format("{0:0%} calm  {1:0%} exposed", session.Progress, session.Exposure), session.Exposure > 0.5f ? UiPalette.Danger : UiPalette.Accent, session.Exposure);
            else
                hiding.Set(null, "not hiding", UiPalette.TextFaint);
        }
    }
}

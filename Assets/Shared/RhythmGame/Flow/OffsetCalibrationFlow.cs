using System;
using System.Collections.Generic;
using GameHub.Common;

namespace GameHub.RhythmGame
{
    public sealed class OffsetCalibrationFlow
    {
        private const int Taps = 16;
        private const double Interval = 0.5;
        private const double LeadIn = 1.0;
        private const double MaxError = 0.2;
        private const int WarmupBeats = 2;
        private const float PulseDecay = 8f;
        private const int ApplyAction = 1;
        private const int CancelAction = 2;
        private const int RestartAction = 3;

        private static readonly KeyHint[] TapHints =
        {
            new("Tap", 0, HintKey.Lanes),
            new("Cancel", CancelAction, HintKey.Pause),
        };

        private static readonly KeyHint[] DoneHints =
        {
            new("Apply", ApplyAction, HintKey.Confirm),
            new("Again", RestartAction, HintKey.Of("R", PadBindings.Reset)),
            new("Cancel", CancelAction, HintKey.Back),
        };

        private readonly SessionContext context;
        private readonly IMetronome metronome;
        private readonly LaneInput input;
        private readonly List<double> offsets = new(Taps);

        private RhythmCalibration? view;
        private int result;
        private bool done;

        public OffsetCalibrationFlow(SessionContext context)
        {
            this.context = context;
            metronome = context.Host.Metronome;
            input = new LaneInput(context.Host.LaneKeys, context.Bindings);
        }

        private RhythmCalibration View => view!;

        public void Enter()
        {
            view = new RhythmCalibration(context.Stage.Layers, Taps, (float)MaxError);
            context.Host.ShowCursor(true);
            input.Reload();
            Restart();
        }

        public void Leave()
        {
            metronome.Silence();
            view?.Close();
            view = null;
        }

        public Navigation Tick()
        {
            metronome.Tick();
            double beat = (metronome.Now - metronome.FirstClick) / Interval;
            View.SetBeat(beat < 0d ? 0f : MathF.Exp(-(float)(beat - Math.Floor(beat)) * PulseDecay));
            View.Tick();

            int clicked = context.ClickedHint();
            if (clicked == CancelAction || (done ? MenuKeys.Back() : MenuKeys.Pause()))
            {
                context.Sounds.Back();
                return Navigation.Back;
            }

            if (done)
                return TickDone(clicked);

            input.Tick();
            if (input.AnyPressed)
                RecordTap(beat);
            return Navigation.None;
        }

        private Navigation TickDone(int clicked)
        {
            if (clicked == RestartAction || MenuKeys.Reset())
            {
                Restart();
                return Navigation.None;
            }

            if (clicked != ApplyAction && !MenuKeys.Confirm())
                return Navigation.None;

            RhythmSettings.SetAudioOffset(result);
            context.Sounds.Confirm();
            context.Stage.Overlay.Toast(FormattableString.Invariant($"Audio offset {result:+0;-0;0} ms"));
            return Navigation.Back;
        }

        private void Restart()
        {
            metronome.Play(metronome.Now + LeadIn, Interval);
            offsets.Clear();
            done = false;
            View.Restart();
            context.KeyBar.SetHints(TapHints);
        }

        private void RecordTap(double beat)
        {
            int nearest = (int)Math.Round(beat);
            double error = (beat - nearest) * Interval;
            if (nearest < WarmupBeats || Math.Abs(error) > MaxError)
                return;

            offsets.Add(error);
            View.AddTap(error);
            if (offsets.Count < Taps)
                return;

            offsets.Sort();
            result = (int)Math.Round(offsets[offsets.Count / 2] * 1000d);
            done = true;
            metronome.Silence();
            View.ShowResult(result);
            context.KeyBar.SetHints(DoneHints);
        }
    }
}

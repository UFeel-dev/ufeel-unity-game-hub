using System.Collections.Generic;
using System.Globalization;
using System.Text;
using GameHub.Common;
using GameHub.Speech;
using UFeel;

namespace GameHub.Survivor
{
    public sealed class SurvivorVoiceOverlay : ISurvivorOverlay
    {
        private const int MaxEntries = 6;

        private readonly IUiLayer layer;
        private readonly IUiNode root;
        private readonly IUiText text;
        private readonly SurvivorSpeechCommandAdapter voice;
        private readonly Queue<string> entries = new();
        private readonly StringBuilder builder = new();
        private string? shownHeld;
        private bool shownEnabled;

        public SurvivorVoiceOverlay(IUiLayers layers, SurvivorSpeechCommandAdapter voice)
        {
            this.voice = voice;
            layer = layers.Layer("SurvivorVoiceDebug", UiLayerOrder.Overlay, hideUnderMenus: false);
            root = layer.Group(new UiRect(0f, 0f, 1f, 1f));
            text = layer.Text(new UiRect(0f, 0f, 460f, 420f), UiType.Tiny, false, TextAlign.Left, UiPalette.Text, root);
            text.Outline = 6;
            root.Visible = false;
            voice.Decided += OnDecided;
        }

        public bool Visible
        {
            get
            {
                return root.Visible;
            }

            set
            {
                root.Visible = value;
                Refresh();
            }
        }

        public void Tick(float unscaledDelta)
        {
            if (root.Visible && (voice.HeldCommand != shownHeld || voice.IsVoiceInputEnabled != shownEnabled))
                Refresh();
        }

        private static string Describe(VoiceDecision decision)
        {
            CultureInfo c = CultureInfo.InvariantCulture;
            SpeechUtterance utterance = decision.Utterance;
            StringBuilder line = new();
            line.AppendFormat(c, "\"{0}\" peak {1:0.000}", utterance.Text, utterance.PeakLevel);
            if (decision.Early)
                line.Append(" early");

            line.Append("\n  ");
            for (int i = 0; i < utterance.Words.Count; i++)
            {
                SpeechWord word = utterance.Words[i];
                if (i > 0)
                    line.Append(" | ");

                line.AppendFormat(c, "{0} {1:0.00}", word.Text, word.Confidence);
            }

            line.Append("\n  ");
            VoiceParse parse = decision.Parse;
            if (parse.Rejection != VoiceRejection.None)
                line.AppendFormat(c, "rejected {0}, {1} extra", parse.Rejection, parse.ExtraWords);
            else if (decision.Actions.Count > 0)
                line.Append("-> ").AppendJoin(", ", decision.Actions);
            else
                line.Append("heard ").AppendJoin(", ", HitIds(parse.Hits));

            return line.ToString();
        }

        private static IEnumerable<string> HitIds(IReadOnlyList<VoiceHit> hits)
        {
            foreach (VoiceHit hit in hits)
                yield return hit.CommandId;
        }

        private void OnDecided(VoiceDecision decision)
        {
            entries.Enqueue(Describe(decision));
            while (entries.Count > MaxEntries)
                entries.Dequeue();

            Refresh();
        }

        private void Refresh()
        {
            if (!root.Visible)
                return;

            System.Numerics.Vector2 size = layer.Size;
            text.Rect = new UiRect(UiType.Margin, (size.Y / 2f) - 210f, 460f, 420f);
            shownHeld = voice.HeldCommand;
            shownEnabled = voice.IsVoiceInputEnabled;
            builder.Clear().Append(shownEnabled ? "Voice on" : "Voice off");
            if (shownHeld != null)
                builder.Append(" - held ").Append(shownHeld);

            foreach (string entry in entries)
                builder.Append('\n').Append(entry);

            text.Text = builder.ToString();
        }
    }
}

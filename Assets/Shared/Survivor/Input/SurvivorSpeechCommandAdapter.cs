using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GameHub.Common;
using GameHub.Platform;
using GameHub.Speech;
using UFeel;

namespace GameHub.Survivor
{
    public sealed class SurvivorSpeechCommandAdapter : SurvivorEntity
    {
        private static readonly SpeechEndpointer DefaultEndpointer = new(SpeechEndpointerMode.Default, 0.5f);

        private readonly VoiceMatchSettings settings = new();
        private readonly List<string> actions = new();
        private readonly List<VoiceCombo> combos = new();
        private readonly SurvivorVoiceTuning defaults;
        private VoiceListener? listener;
        private bool isListening;
        private bool isStarting;
        private bool isVoiceInputEnabled;
        private int listeningGeneration;

        public SurvivorSpeechCommandAdapter(SurvivorVoiceTuning defaults)
        {
            this.defaults = defaults;
            Tuning.CopyFrom(defaults);
            Tuning.ApplyTo(settings);
        }

        public event Action<string>? ActionRecognized;

        public event Action<VoiceDecision>? Decided;

        public bool IsVoiceInputEnabled => isVoiceInputEnabled;

        public SurvivorVoiceTuning Tuning { get; } = new();

        public bool WarnsUnknownWords { get; set; }

        public string? HeldCommand => listener?.Combos.Held;

        public async Task<bool> StartListeningAsync(VoiceVocabulary vocabulary)
        {
            SurvivorGuard.NotNull(vocabulary, nameof(vocabulary));
            if (isListening)
                return true;
            if (isStarting)
                return false;

            isStarting = true;
            int generation = ++listeningGeneration;

            try
            {
                SpeechLanguage selectedLanguage = HubServices.UFeel.SpeechLanguage;
                bool modelReady = await HubServices.UFeel.SetSpeechLanguageAsync(selectedLanguage);
                if (generation != listeningGeneration || !IsActive)
                    return false;

                if (!modelReady)
                {
                    HubServices.Log.Failure($"Survivor could not load UFeel's {selectedLanguage} speech model.");
                    return false;
                }

                isListening = true;
                UpdateVocabulary(vocabulary);
                HubServices.UFeel.SetSpeechEndpointer(Tuning.Endpointer);
                SetVoiceInputEnabled(true);
                return true;
            }
            finally
            {
                if (generation == listeningGeneration)
                    isStarting = false;
            }
        }

        public void StopListening()
        {
            listeningGeneration++;
            bool wasListening = isListening;
            bool shouldStop = isVoiceInputEnabled;
            isListening = false;
            isStarting = false;
            isVoiceInputEnabled = false;
            listener = null;
            if (shouldStop)
                HubServices.UFeel.StopSpeech();

            if (!wasListening)
                return;

            HubServices.UFeel.ClearSpeechVocabulary();
            HubServices.UFeel.ClearSpeechUtterances();
            HubServices.UFeel.SetSpeechEndpointer(DefaultEndpointer);
        }

        public void UpdateVocabulary(VoiceVocabulary vocabulary)
        {
            SurvivorGuard.NotNull(vocabulary, nameof(vocabulary));
            if (!isListening)
                return;

            listener = new VoiceListener(vocabulary, settings);
            listener.Decided += OnDecided;
            listener.Combos.SetCombos(combos);
            HubServices.UFeel.SetSpeechVocabulary(vocabulary.GrammarPhrases());
            HubServices.UFeel.ClearSpeechUtterances();
            if (WarnsUnknownWords)
                WarnUnknownWords(vocabulary.GrammarPhrases());
        }

        public void SetCombos(IEnumerable<VoiceCombo> available)
        {
            combos.Clear();
            combos.AddRange(available);
            listener?.Combos.SetCombos(combos);
        }

        public void ResetListener()
        {
            listener?.Reset();
            HubServices.UFeel.ClearSpeechUtterances();
        }

        public void ApplyTuning()
        {
            Tuning.ApplyTo(settings);
            if (isListening)
                HubServices.UFeel.SetSpeechEndpointer(Tuning.Endpointer);
        }

        public void ResetTuning()
        {
            Tuning.CopyFrom(defaults);
            ApplyTuning();
        }

        public override void Tick(float deltaTime)
        {
            if (!isListening || listener == null)
                return;

            if (!UiFocus.IsFree)
            {
                ResetListener();
                return;
            }

            if (HubServices.Keys.Down(KeyAction.ToggleVoiceInput))
                SetVoiceInputEnabled(!isVoiceInputEnabled);

            float now = HubServices.Clock.UnscaledTime;
            actions.Clear();
            while (HubServices.UFeel.TryDequeueSpeechUtterance(out SpeechUtterance? utterance))
            {
                if (isVoiceInputEnabled)
                    listener.Process(utterance, now, actions);
            }

            listener.Tick(now, actions);
            foreach (string action in actions)
                ActionRecognized?.Invoke(action);
        }

        protected override void OnRemoved()
        {
            StopListening();
        }

        private static async void WarnUnknownWords(IReadOnlyList<string> phrases)
        {
            SpeechLanguage language = HubServices.UFeel.SpeechLanguage;
            IEnumerable<string> words = phrases
                .SelectMany(phrase => phrase.Split(' ', '\''))
                .Where(word => word.Length > 0)
                .Distinct();
            foreach (string word in words)
            {
                if (!await HubServices.UFeel.IsSpeechWordKnownAsync(word))
                    HubServices.Log.Warning($"The {language} speech model does not know the Survivor voice word '{word}'.");
            }
        }

        private void OnDecided(VoiceDecision decision)
        {
            Decided?.Invoke(decision);
        }

        private void SetVoiceInputEnabled(bool enabled)
        {
            if (!isListening || enabled == isVoiceInputEnabled)
                return;

            isVoiceInputEnabled = enabled;
            listener?.Reset();
            if (enabled)
                HubServices.UFeel.StartSpeech();
            else
                HubServices.UFeel.StopSpeech();
        }
    }
}

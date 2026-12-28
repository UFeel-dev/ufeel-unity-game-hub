using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;
using GameHub.Speech;
using UFeel;

namespace GameHub.EscapeRoom
{
    public sealed class EscapeGame
    {
        private const int MaxExtraWords = 2;
        private const float EndSilenceSeconds = 0.3f;
        private const float HeardSeconds = 3f;
        private const float HintSeconds = 60f;
        private const float RadioPause = 5f;
        private const float EndDelay = 2f;
        private const float EndFadeSeconds = 1f;
        private const float EndSeconds = EndFadeSeconds + 6f;
        private const float DoorShutDistance = 1.2f;
        private const float EdgeMargin = 0.04f;

        private readonly IEscapeStage stage;
        private readonly EscapeHud hud;
        private readonly VoiceMatchSettings voiceSettings = new() { MaxExtraWords = MaxExtraWords };
        private readonly List<string> spoken = new();
        private readonly EscapeRun run = new();

        private EscapeRoomTexts texts;
        private VoiceListener listener;
        private EscapeStep step;
        private bool[] heard = Array.Empty<bool>();
        private bool started;
        private bool doorShut;
        private bool wayBackOpen;
        private bool endShown;
        private bool left;
        private bool promptShown;
        private float seconds;
        private float stepSeconds;
        private float heardSeconds;
        private float radioWait;

        public EscapeGame(IEscapeStage stage, IUiLayers layers)
        {
            this.stage = stage;
            hud = new EscapeHud(layers);
            texts = EscapeRoomTexts.For(HubServices.UFeel.SpeechLanguage);
            listener = new VoiceListener(texts.Voice, voiceSettings);
            stage.SetClues(texts);
            HubServices.UFeel.SpeechLanguageChanged += OnLanguageChanged;
        }

        public void Close()
        {
            HubServices.UFeel.SpeechLanguageChanged -= OnLanguageChanged;
            HubServices.UFeel.ClearSpeechVocabulary();
            hud.Close();
        }

        public void Tick(float deltaTime)
        {
            if (!started)
            {
                if (PlayerScene.Name == SceneNames.Hub)
                    return;

                Begin();
            }

            seconds += deltaTime;
            stepSeconds += deltaTime;
            if (step == EscapeStep.Finished)
                TickEnd();
            else
                TickStep(deltaTime);

            if (!doorShut && stage.DistanceInside >= DoorShutDistance)
            {
                doorShut = true;
                stage.ShutDoor();
            }

            hud.Update(texts, step, promptShown, Anchor(), heard, deltaTime);
        }

        private void Begin()
        {
            started = true;
            run.Start(seconds);
            HubServices.UFeel.SetSpeechVocabulary(texts.Vocabulary);
            HubServices.UFeel.SetSpeechEndpointer(new SpeechEndpointer(SpeechEndpointerMode.Fast, EndSilenceSeconds));
            HubServices.UFeel.StartSpeech();
            StartStep(EscapeStep.Light);
        }

        private void StartStep(EscapeStep next)
        {
            step = next;
            stepSeconds = 0f;
            promptShown = false;
            heard = Array.Empty<bool>();
            listener.Reset();
            HubServices.UFeel.ClearSpeechUtterances();
        }

        private void TickStep(float deltaTime)
        {
            if (stepSeconds >= HintSeconds || (UiFocus.IsFree && HubServices.Keys.Down(KeyAction.Hint)))
                promptShown = true;

            if (step is EscapeStep.Light or EscapeStep.Radio)
            {
                radioWait -= deltaTime;
                if (radioWait <= 0f)
                    radioWait = stage.PlayRadio() + RadioPause;
            }

            Listen(deltaTime);
            if (!spoken.Contains(texts.CommandId(step)!))
                return;

            run.Complete(seconds);
            stage.Play(step);
            if (step == EscapeStep.Door)
                wayBackOpen = GameFlow.OpenWayBack();
            StartStep(step + 1);
        }

        private void Listen(float deltaTime)
        {
            spoken.Clear();
            heardSeconds -= deltaTime;
            if (heardSeconds <= 0f)
                heard = Array.Empty<bool>();

            if (!UiFocus.IsFree)
            {
                listener.Reset();
                HubServices.UFeel.ClearSpeechUtterances();
                return;
            }

            while (HubServices.UFeel.TryDequeueSpeechUtterance(out SpeechUtterance? utterance))
            {
                listener.Process(utterance, seconds, spoken);
                heard = texts.Heard(step, utterance.Text);
                heardSeconds = HeardSeconds;
            }
        }

        private void TickEnd()
        {
            if (!endShown && stepSeconds >= EndDelay)
            {
                endShown = true;
                HubServices.Sounds.Play(SoundCue.Win);
                hud.ShowEnd(texts.EndTitle, run, EndFadeSeconds);
            }

            if (left || stepSeconds < EndDelay + EndSeconds)
                return;

            left = true;
            if (wayBackOpen)
                hud.HideEnd(EndFadeSeconds);
            else
                GameFlow.ReturnToHub();
        }

        private void OnLanguageChanged()
        {
            texts = EscapeRoomTexts.For(HubServices.UFeel.SpeechLanguage);
            listener = new VoiceListener(texts.Voice, voiceSettings);
            stage.SetClues(texts);
            if (!started)
                return;

            HubServices.UFeel.SetSpeechVocabulary(texts.Vocabulary);
            if (step != EscapeStep.Finished)
                StartStep(step);
        }

        private Vector2? Anchor()
        {
            Vector2? point = step == EscapeStep.Finished ? null : stage.Project(step);
            return point is { X: >= EdgeMargin and <= 1f - EdgeMargin, Y: >= EdgeMargin and <= 1f - EdgeMargin } ? point : null;
        }
    }
}

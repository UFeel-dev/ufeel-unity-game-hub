using System;
using System.Collections;
using System.Collections.Generic;
using GameHub.Speech;
using GameHub.Common;
using TMPro;
using UFeel;
using UnityEngine;

namespace GameHub.EscapeRoom
{
    public class SpeechManager : MonoBehaviour
    {
        private const int MaxExtraWords = 2;
        private const float EndSilenceSeconds = 0.3f;
        private const float TextFadeDelay = 3f;
        private const float CommandVolume = 0.5f;
        private const float HeardSeconds = 3f;
        private const float EdgeMargin = 0.04f;
        private const float EndFadeSeconds = 1f;
        private const float DoorShutDistance = 1.2f;

        private static readonly WaitForSeconds HintDelay = new(60f);
        private static readonly WaitForSeconds RadioPause = new(5f);
        private static readonly WaitForSeconds EndScreenDelay = new(2f);
        private static readonly WaitForSeconds EndHold = new(EndFadeSeconds + 6f);

        [Header("Scene References")]
        [SerializeField] private VoiceDoorController doorController;
        [SerializeField] private VoiceWindowController windowController;
        [SerializeField] private AudioSource radioAudio;
        [SerializeField] private AudioSource windAudio;
        [SerializeField] private AudioSource tvAudio;
        [SerializeField] private Light roomLight;
        [SerializeField] private Light dummyLight;
        [SerializeField] private Light blueLight;

        [Header("TV")]
        [SerializeField] private Renderer tvRenderer;

        [Header("Scene Hints")]
        [SerializeField] private GameObject radioHintText;
        [SerializeField] private GameObject windowHintText;
        [SerializeField] private GameObject windowHintTextLeft;
        [SerializeField] private GameObject windowHintTextRight;
        [SerializeField] private GameObject tvHintText;
        [SerializeField] private GameObject bookHintText;

        [Header("End Game")]
        [SerializeField] private Transform[] stepAnchors = Array.Empty<Transform>();

        private readonly VoiceMatchSettings voiceSettings = new() { MaxExtraWords = MaxExtraWords };
        private readonly List<string> voiceActions = new();
        private readonly EscapeRun run = new();

        private EscapeRoomTexts texts = EscapeRoomTexts.French;
        private EscapeStep currentStep;
        private Coroutine? hintTimerRoutine;
        private Coroutine radioLoopRoutine;
        private bool started;
        private bool doorShut;
        private bool wayBackOpen;
        private Camera? viewCamera;
        private EscapeStep anchorStep = EscapeStep.Finished;
        private Vector3? anchorPoint;
        private VoiceListener listener = null!;
        private EscapeHud hud;
        private bool promptShown;
        private bool[] heard = Array.Empty<bool>();
        private float heardTime;

        private void Awake()
        {
            hud = new EscapeHud(new UnityUiLayers(UiKit.Shared, transform));

            foreach (GameObject sceneHint in new[] { radioHintText, windowHintText, windowHintTextLeft, windowHintTextRight, tvHintText, bookHintText })
            {
                if (sceneHint != null && sceneHint.TryGetComponent(out TMP_Text text))
                    WorldText.Style(text, false, text.color);
            }

            ApplyLanguage();
            UFeelAPI.SpeechToText.LanguageChanged += OnLanguageChanged;
        }

        private void Update()
        {
            if (!started)
            {
                if (PlayerScene.Name == SceneNames.Hub)
                    return;

                Begin();
            }

            if (KeyBinds.Up(KeyAction.RestartListening))
                UFeelAPI.SpeechToText.StartDetection();

            if (KeyBinds.Down(KeyAction.Hint))
                promptShown = true;

            voiceActions.Clear();
            while (UFeelAPI.SpeechToText.TryDequeueUtterance(out SpeechUtterance? utterance))
            {
                listener.Process(utterance, Time.time, voiceActions);
                heard = texts.Heard(currentStep, utterance.Text);
                heardTime = HeardSeconds;
            }

            heardTime -= Time.deltaTime;
            if (heardTime <= 0f)
                heard = Array.Empty<bool>();

            ShutDoorBehindPlayer();
            hud.Update(texts, currentStep, promptShown, Anchor(), heard, Time.deltaTime);

            string? expected = texts.CommandId(currentStep);
            if (expected == null || !voiceActions.Contains(expected))
                return;

            GameSounds.Play(SoundCue.MenuConfirm, CommandVolume);
            ExecuteCurrentStep();
        }

        private void OnDestroy()
        {
            UFeelAPI.SpeechToText.LanguageChanged -= OnLanguageChanged;
            UFeelAPI.SpeechToText.ClearVocabulary();
        }

        private static void SetText(GameObject textObject, string value)
        {
            if (textObject == null)
                return;

            if (textObject.TryGetComponent(out TextHalf half))
                half.ChangeText(value);
            else if (textObject.TryGetComponent(out TMP_Text text))
                text.text = value;
        }

        private static IEnumerator FadeInText(GameObject textObject, float duration)
        {
            if (textObject == null || !textObject.TryGetComponent(out TextMeshPro text))
                yield break;

            yield return new WaitForSeconds(TextFadeDelay);

            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                text.alpha = time / duration;
                yield return null;
            }

            text.alpha = 1f;
        }

        private void ApplyLanguage()
        {
            texts = EscapeRoomTexts.For(UFeelAPI.SpeechToText.Language);
            listener = new VoiceListener(texts.Voice, voiceSettings);
            SetText(radioHintText, texts.RadioClue);
            SetText(windowHintText, texts.WindowClue);
            SetText(windowHintTextLeft, texts.WindowClue);
            SetText(windowHintTextRight, texts.WindowClue);
            SetText(tvHintText, texts.TvClue);
            SetText(bookHintText, texts.BookClue);
        }

        private void OnLanguageChanged()
        {
            ApplyLanguage();
            if (!started)
                return;

            UFeelAPI.SpeechToText.SetVocabulary(texts.Vocabulary);
            HideHint();
            SetStep(currentStep);
        }

        private void Begin()
        {
            started = true;
            run.Start(Time.time);
            UFeelAPI.SpeechToText.SetVocabulary(texts.Vocabulary);
            UFeelAPI.SpeechToText.SetEndpointer(new SpeechEndpointer(SpeechEndpointerMode.Fast, EndSilenceSeconds));
            UFeelAPI.SpeechToText.StartDetection();
            radioLoopRoutine = StartCoroutine(LoopRadio());
            SetStep(EscapeStep.Light);
        }

        private void SetStep(EscapeStep step)
        {
            currentStep = step;
            if (texts.CommandId(step) == null)
                return;

            listener.Reset();
            UFeelAPI.SpeechToText.ClearUtterances();
            heard = Array.Empty<bool>();

            if (hintTimerRoutine != null)
                StopCoroutine(hintTimerRoutine);

            hintTimerRoutine = StartCoroutine(ShowHintAfterDelay());
        }

        private void ExecuteCurrentStep()
        {
            HideHint();
            run.Complete(Time.time);

            switch (currentStep)
            {
                case EscapeStep.Light:
                    TurnOnLight();
                    break;
                case EscapeStep.Radio:
                    TurnOffRadio();
                    break;
                case EscapeStep.Window:
                    CloseWindow();
                    break;
                case EscapeStep.BlueLight:
                    TurnOnBlueLight();
                    break;
                case EscapeStep.Tv:
                    TurnOnTv();
                    break;
                case EscapeStep.Door:
                    OpenDoor();
                    break;
            }
        }

        private void TurnOnLight()
        {
            roomLight.enabled = true;
            dummyLight.enabled = true;
            radioHintText.SetActive(true);
            windowHintTextLeft.SetActive(true);
            windowHintTextRight.SetActive(true);
            SetStep(EscapeStep.Radio);
        }

        private void TurnOffRadio()
        {
            if (radioLoopRoutine != null)
                StopCoroutine(radioLoopRoutine);

            if (radioAudio != null)
                radioAudio.Stop();

            if (radioHintText != null)
                radioHintText.SetActive(false);

            SetStep(EscapeStep.Window);
        }

        private void CloseWindow()
        {
            if (windowController != null)
            {
                windowController.Close();
                StartCoroutine(RevealWindowHint());
            }

            if (windAudio != null)
                windAudio.Stop();

            SetStep(EscapeStep.BlueLight);
        }

        private void TurnOnBlueLight()
        {
            if (blueLight != null && roomLight != null && dummyLight != null && bookHintText != null)
            {
                roomLight.enabled = false;
                dummyLight.enabled = false;
                blueLight.enabled = true;

                if (windowHintText != null)
                    windowHintText.SetActive(false);

                StartCoroutine(FadeInText(bookHintText, 3f));
            }

            SetStep(EscapeStep.Tv);
        }

        private void TurnOnTv()
        {
            if (blueLight != null)
                blueLight.enabled = false;

            if (bookHintText != null)
                bookHintText.SetActive(false);

            if (tvRenderer != null)
                StartCoroutine(FadeInTv(1.5f));

            if (tvHintText != null)
                StartCoroutine(FadeInText(tvHintText, 3f));

            SetStep(EscapeStep.Door);
        }

        private void OpenDoor()
        {
            if (doorController != null)
                doorController.Open();

            wayBackOpen = GameFlow.OpenWayBack();
            if (roomLight != null)
                roomLight.enabled = true;

            SetStep(EscapeStep.Finished);
            StartCoroutine(ShowEndScreen());
        }

        private void HideHint()
        {
            if (hintTimerRoutine != null)
            {
                StopCoroutine(hintTimerRoutine);
                hintTimerRoutine = null;
            }

            promptShown = false;
        }

        private IEnumerator ShowHintAfterDelay()
        {
            yield return HintDelay;
            promptShown = true;
        }

        private static Vector3? BoundsCenter(Transform root)
        {
            Bounds? bounds = null;
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>())
            {
                if (renderer.TryGetComponent(out TMP_Text _))
                    continue;

                Bounds box = renderer.bounds;
                if (bounds is Bounds merged)
                {
                    merged.Encapsulate(box);
                    bounds = merged;
                }
                else
                {
                    bounds = box;
                }
            }

            return bounds?.center;
        }

        private void ShutDoorBehindPlayer()
        {
            Camera? camera = ViewCamera();
            if (doorShut || doorController == null || camera == null || doorController.DistanceInside(camera.transform.position) < DoorShutDistance)
                return;

            doorShut = true;
            doorController.Close();
        }

        private Camera? ViewCamera()
        {
            if (viewCamera == null || !viewCamera.isActiveAndEnabled)
            {
                FirstPersonController player = FindAnyObjectByType<FirstPersonController>();
                viewCamera = player != null ? player.ViewCamera : null;
            }

            return viewCamera;
        }

        private System.Numerics.Vector2? Anchor()
        {
            if (anchorStep != currentStep)
            {
                anchorStep = currentStep;
                int index = (int)currentStep;
                anchorPoint = index < stepAnchors.Length && stepAnchors[index] != null ? BoundsCenter(stepAnchors[index]) : null;
            }

            Camera? camera = ViewCamera();
            if (anchorPoint is not Vector3 target || camera == null)
                return null;

            Vector3 point = camera.WorldToViewportPoint(target);
            bool inside = point.z > 0f && point.x >= EdgeMargin && point.x <= 1f - EdgeMargin && point.y >= EdgeMargin && point.y <= 1f - EdgeMargin;
            return inside ? new System.Numerics.Vector2(point.x, 1f - point.y) : null;
        }

        private IEnumerator RevealWindowHint()
        {
            yield return new WaitUntil(() => windowController.IsClosed);

            if (windowHintTextLeft != null)
                windowHintTextLeft.SetActive(false);

            if (windowHintTextRight != null)
                windowHintTextRight.SetActive(false);

            if (windowHintText != null && windowHintText.TryGetComponent(out TextMeshPro text))
                text.alpha = 1f;
        }

        private IEnumerator FadeInTv(float duration)
        {
            Material material = tvRenderer.material;
            material.EnableKeyword("_EMISSION");

            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                Color color = Color.Lerp(Color.black, Color.white, time / duration);
                material.SetColor("_BaseColor", color);
                material.SetColor("_EmissionColor", color * 3f);
                yield return null;
            }

            if (tvAudio != null)
                tvAudio.Play();
        }

        private IEnumerator ShowEndScreen()
        {
            yield return EndScreenDelay;
            GameSounds.Play(SoundCue.Win);
            hud.ShowEnd(texts.EndTitle, run, EndFadeSeconds);
            yield return EndHold;
            if (wayBackOpen)
                hud.HideEnd(EndFadeSeconds);
            else
                GameFlow.ReturnToHub();
        }

        private IEnumerator LoopRadio()
        {
            while (currentStep is EscapeStep.Light or EscapeStep.Radio)
            {
                if (radioAudio != null && radioAudio.clip != null)
                {
                    radioAudio.Play();
                    yield return new WaitForSeconds(radioAudio.clip.length);
                }

                yield return RadioPause;
            }
        }
    }
}

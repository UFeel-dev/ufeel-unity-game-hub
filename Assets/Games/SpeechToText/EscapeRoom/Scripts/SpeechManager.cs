using System;
using System.Collections;
using GameHub.Common;
using TMPro;
using UFeel;
using UnityEngine;

namespace GameHub.EscapeRoom
{
    public class SpeechManager : MonoBehaviour, IEscapeStage
    {
        private const float TextFadeDelay = 3f;
        private const float CommandVolume = 0.5f;
        private const int ScreenColumns = 17;
        private const float BoardWidth = 4.5f;

        private static readonly Color ScreenColor = new(0.04f, 0.1f, 0.45f);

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
        [SerializeField] private GameObject windowHintTextLeft;
        [SerializeField] private GameObject windowHintTextRight;
        [SerializeField] private GameObject tvHintText;
        [SerializeField] private GameObject bookHintText;

        [Header("End Game")]
        [SerializeField] private Transform[] stepAnchors = Array.Empty<Transform>();

        private EscapeGame game;
        private Camera? viewCamera;
        private EscapeStep anchorStep = EscapeStep.Finished;
        private Vector3? anchorPoint;
        private ScreenTyping? tvClue;
        private float? tvTime;

        public float? DistanceInside => doorController != null && ViewCamera() is { } camera ? doorController.DistanceInside(camera.transform.position) : null;

        private void Awake()
        {
            game = new EscapeGame(this, new UnityUiLayers(UiKit.Shared, transform));
        }

        private void Update()
        {
            game.Tick(Time.deltaTime);
            if (tvTime is { } time && tvClue != null)
            {
                SetText(tvHintText, tvClue.At(time));
                tvTime = time + Time.deltaTime;
            }

            if (UiFocus.IsFree && KeyBinds.Up(KeyAction.RestartListening))
                UFeelAPI.SpeechToText.StartDetection();
        }

        private void OnDestroy() => game.Close();

        public System.Numerics.Vector2? Project(EscapeStep step)
        {
            if (anchorStep != step)
            {
                anchorStep = step;
                int index = (int)step;
                anchorPoint = index < stepAnchors.Length && stepAnchors[index] != null ? BoundsCenter(stepAnchors[index]) : null;
            }

            Camera? camera = ViewCamera();
            if (anchorPoint is not Vector3 target || camera == null)
                return null;

            Vector3 point = camera.WorldToViewportPoint(target);
            return point.z > 0f ? new System.Numerics.Vector2(point.x, 1f - point.y) : null;
        }

        public void SetClues(EscapeRoomTexts texts)
        {
            SetText(radioHintText, texts.RadioClue);
            if (windowHintTextLeft != null && windowHintTextLeft.TryGetComponent(out TMP_Text board))
            {
                (string left, string right) = BoardWriting.Split(texts.WindowClue, BoardWidth, text => board.GetPreferredValues(text).x);
                SetText(windowHintTextLeft, left);
                SetText(windowHintTextRight, right);
            }

            tvClue = new ScreenTyping(texts.TvClue, ScreenColumns);
            SetText(bookHintText, texts.BookClue);
        }

        public void Play(EscapeStep step)
        {
            GameSounds.Play(SoundCue.MenuConfirm, CommandVolume);
            switch (step)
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

        public void ShutDoor() => doorController.Close();

        public float PlayRadio()
        {
            if (radioAudio == null || radioAudio.clip == null)
                return 0f;

            radioAudio.Play();
            return radioAudio.clip.length;
        }

        private static void SetText(GameObject textObject, string value)
        {
            if (textObject != null && textObject.TryGetComponent(out TMP_Text text))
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

        private void TurnOnLight()
        {
            roomLight.enabled = true;
            dummyLight.enabled = true;
        }

        private void TurnOffRadio()
        {
            if (radioAudio != null)
                radioAudio.Stop();
        }

        private void CloseWindow()
        {
            if (windowController != null)
            {
                windowController.Close();
                StartCoroutine(StopWindOnceShut());
            }
        }

        private void TurnOnBlueLight()
        {
            if (blueLight != null && roomLight != null && dummyLight != null && bookHintText != null)
            {
                roomLight.enabled = false;
                dummyLight.enabled = false;
                blueLight.enabled = true;
                StartCoroutine(FadeInText(bookHintText, 3f));
            }
        }

        private void TurnOnTv()
        {
            if (blueLight != null)
                blueLight.enabled = false;

            if (bookHintText != null)
                bookHintText.SetActive(false);

            if (tvRenderer != null)
                StartCoroutine(FadeInTv(1.5f));
        }

        private void OpenDoor()
        {
            if (doorController != null)
                doorController.Open();

            if (roomLight != null)
                roomLight.enabled = true;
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

        private Camera? ViewCamera()
        {
            if (viewCamera == null || !viewCamera.isActiveAndEnabled)
            {
                FirstPersonController player = FindAnyObjectByType<FirstPersonController>();
                viewCamera = player != null ? player.ViewCamera : null;
            }

            return viewCamera;
        }

        private IEnumerator StopWindOnceShut()
        {
            yield return new WaitUntil(() => windowController.AreCasementsShut);

            if (windAudio != null)
                windAudio.Stop();
        }

        private IEnumerator FadeInTv(float duration)
        {
            Material material = tvRenderer.material;
            material.EnableKeyword("_EMISSION");

            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                Color color = Color.Lerp(Color.black, ScreenColor, time / duration);
                material.SetColor("_BaseColor", color);
                material.SetColor("_EmissionColor", color.linear * 3f);
                yield return null;
            }

            if (tvAudio != null)
                tvAudio.Play();

            tvTime = 0f;
        }
    }
}

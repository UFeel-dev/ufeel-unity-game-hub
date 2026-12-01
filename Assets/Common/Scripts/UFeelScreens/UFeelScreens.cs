using System.IO;
using GameHub.Sessions;
using UFeel;
using UnityEngine;

namespace GameHub.Common
{
    public sealed class UFeelScreens : MonoBehaviour
    {
        private const float ToastOffset = 40f;

        private static UFeelScreens? instance;
        private static bool startupCheckShown;

        private readonly PointerInput mouse = new();
        private readonly SessionRecorder recorder = new(Path.Combine(Application.persistentDataPath, "Sessions"), () => PlayerScene.Name);

        private CameraPanel cameraPanel;
        private ConsentScreen consent;
        private StartupCheckScreen startupCheck;
        private MicrophonePanel microphone;
        private CameraSourcePanel cameraSource;
        private EyeTrackingCalibrationScreen eyeTrackingCalibration;
        private EmotionCalibrationScreen emotionCalibration;
        private CalibrationToast toast;

        private static bool IsCalibrating => UFeelAPI.EyeTracking.IsCalibrating || UFeelAPI.Emotion.IsCalibrating;

        public static void ShowMicrophone()
        {
            if (instance != null)
                instance.microphone.Show();
        }

        public static void ShowCameraSource()
        {
            if (instance != null && !IsCalibrating)
                instance.cameraSource.Show();
        }

        public static void ShowStartupCheck()
        {
            if (instance != null && !IsCalibrating && !instance.consent.IsVisible)
                instance.startupCheck.Show();
        }

        public static void ShowConsent()
        {
            if (instance == null || IsCalibrating)
                return;

            instance.startupCheck.Hide();
            instance.consent.Show();
        }

        public static void BeginEyeTrackingCalibration()
        {
            if (instance == null || IsCalibrating || instance.consent.IsVisible)
                return;

            instance.startupCheck.Hide();
            instance.eyeTrackingCalibration.Begin();
        }

        public static void BeginEmotionCalibration()
        {
            if (instance == null || IsCalibrating || instance.consent.IsVisible)
                return;

            instance.startupCheck.Hide();
            instance.emotionCalibration.Begin();
        }

        public static void ResetEmotionCalibration()
        {
            if (instance != null)
                instance.emotionCalibration.Reset();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (instance == null)
                new GameObject(nameof(UFeelScreens)).AddComponent<UFeelScreens>();
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            UiKit kit = UiKit.Shared;
            RectTransform canvas = UiCanvas.Create("UFeelScreens", transform, UiCanvas.SystemOrder);
            cameraPanel = new CameraPanel(kit, canvas);
            startupCheck = new StartupCheckScreen(kit, canvas);
            microphone = new MicrophonePanel(kit, canvas);
            cameraSource = new CameraSourcePanel(kit, canvas);
            toast = new CalibrationToast(new Toast(kit, canvas, new Vector2(0.5f, 1f), ToastOffset));
            eyeTrackingCalibration = new EyeTrackingCalibrationScreen(kit, canvas, toast);
            emotionCalibration = new EmotionCalibrationScreen(kit, canvas, toast);
            consent = new ConsentScreen(kit, canvas);

            if (!UFeelAPI.Consent.IsGiven)
                consent.Show();
            else
                ShowStartupCheckOnce();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStartupCheck()
        {
            startupCheckShown = false;
        }

        private void ShowStartupCheckOnce()
        {
            if (startupCheckShown)
                return;

            startupCheckShown = true;
            startupCheck.Show();
        }

        private void OnEnable()
        {
            UFeelAPI.SpeechToText.MicrophonesChanged += OnMicrophonesChanged;
        }

        private void OnDisable()
        {
            UFeelAPI.SpeechToText.MicrophonesChanged -= OnMicrophonesChanged;
        }

        private void OnDestroy()
        {
            if (instance != this)
                return;

            recorder.Finish();
            microphone.Hide();
            cameraSource.Hide();
            startupCheck.Hide();
            UFeelAPI.CameraFeed.IsCapturing = false;
            instance = null;
        }

        private void Update()
        {
            float deltaTime = Time.unscaledDeltaTime;
            mouse.Tick();
            recorder.Tick();

            bool consenting = consent.IsVisible;
            if (consent.Tick(deltaTime, mouse))
            {
                ShowStartupCheckOnce();
            }
            else if (consenting)
            {
            }
            else if (KeyBinds.Down(KeyAction.CameraPanel))
            {
                cameraPanel.Toggle();
            }
            else if (KeyBinds.Down(KeyAction.EmotionCalibration))
            {
                BeginEmotionCalibration();
            }
            else if (KeyBinds.Down(KeyAction.EyeTrackingCalibration))
            {
                BeginEyeTrackingCalibration();
            }
            else if (!IsCalibrating && KeyBinds.Down(KeyAction.Microphone))
            {
                microphone.Toggle();
            }
            else if (KeyBinds.Down(KeyAction.StartupCheck))
            {
                if (startupCheck.IsVisible)
                    startupCheck.Hide();
                else
                    ShowStartupCheck();
            }

            UFeelAPI.CameraFeed.IsCapturing = cameraPanel.IsVisible || emotionCalibration.IsShown || startupCheck.IsVisible;
            cameraPanel.Tick();
            startupCheck.Tick(deltaTime, mouse, !microphone.IsVisible && !cameraSource.IsVisible);
            microphone.Tick(deltaTime, mouse);
            cameraSource.Tick(deltaTime, mouse);
            eyeTrackingCalibration.Tick(deltaTime);
            emotionCalibration.Tick();
            toast.Tick(deltaTime, eyeTrackingCalibration.Hint);
        }

        private void OnApplicationQuit()
        {
            recorder.Finish();
        }

        private void OnMicrophonesChanged()
        {
            microphone.OnMicrophonesChanged();
        }
    }
}

using GameHub.Platform;

namespace GameHub.Common
{
    public sealed class UFeelOverlay
    {
        private static UFeelOverlay? current;
        private static bool startupCheckShown;

        private readonly ICameraPanel cameraPanel;
        private readonly ConsentScreen consent;
        private readonly StartupCheckScreen startupCheck;
        private readonly MicrophonePanel microphone;
        private readonly CameraSourcePanel cameraSource;
        private readonly PlayersPanel players;
        private readonly EyeTrackingCalibrationScreen eyeTrackingCalibration;
        private readonly EmotionCalibrationScreen emotionCalibration;
        private readonly CalibrationToast toast;
        private readonly HandControlView hands;
        private readonly EyeControlView eyes;
        private bool returnToStartupCheck;
        private float? pausedTimeScale;

        public UFeelOverlay(IHubUi ui, IUFeelViews views)
        {
            cameraPanel = views.CameraPanel();
            startupCheck = new StartupCheckScreen(ui, ShowCameraSource, BeginEyeTrackingCalibration, BeginEmotionCalibration);
            microphone = new MicrophonePanel(ui);
            cameraSource = new CameraSourcePanel(ui);
            players = new PlayersPanel(ui);
            toast = new CalibrationToast(views.Toast());
            eyeTrackingCalibration = new EyeTrackingCalibrationScreen(ui, views.EyeTrackingCalibration(), toast);
            emotionCalibration = new EmotionCalibrationScreen(ui, views.EmotionCalibration(), toast);
            consent = new ConsentScreen(ui);
            hands = new HandControlView(views.HandLayer());
            eyes = new EyeControlView(views.EyeLayer());
        }

        private static bool IsCalibrating => HubServices.UFeel.IsEyeTrackingCalibrating || HubServices.UFeel.IsEmotionCalibrating;

        public static bool IsShowingStartup =>
            current != null &&
            (current.consent.IsVisible || current.startupCheck.IsVisible || current.returnToStartupCheck ||
             current.cameraSource.IsVisible || current.microphone.IsVisible || IsCalibrating);

        public static void ShowMessage(string message) => current?.toast.ShowMessage(message);

        public static void ShowMicrophone() => current?.microphone.Show();

        public static void ShowCameraSource()
        {
            if (current != null && !IsCalibrating)
                current.cameraSource.Show();
        }

        public static void ShowPlayers()
        {
            if (current != null && !IsCalibrating)
                current.players.Show();
        }

        public static void ShowStartupCheck()
        {
            if (current != null && !IsCalibrating && !current.consent.IsVisible)
                current.startupCheck.Show();
        }

        public static void ShowConsent()
        {
            if (current == null || IsCalibrating)
                return;

            current.startupCheck.Hide();
            current.consent.Show();
        }

        public static void BeginEyeTrackingCalibration()
        {
            if (current == null || IsCalibrating || current.consent.IsVisible)
                return;

            current.returnToStartupCheck = current.startupCheck.IsVisible;
            current.startupCheck.Hide();
            current.eyeTrackingCalibration.Begin();
        }

        public static void BeginEmotionCalibration()
        {
            if (current == null || IsCalibrating || current.consent.IsVisible)
                return;

            current.returnToStartupCheck = current.startupCheck.IsVisible;
            current.startupCheck.Hide();
            current.emotionCalibration.Begin();
        }

        public static void ResetEmotionCalibration() => current?.emotionCalibration.Reset();

        /// <summary>Shows the startup check again on the next start, for engines keeping static state between play sessions.</summary>
        public static void ResetSession()
        {
            startupCheckShown = false;
            CameraCapture.Reset();
            HandControl.Reset();
            EyeControl.Reset();
        }

        public void Start()
        {
            current = this;
            HubServices.UFeel.MicrophonesChanged += microphone.OnDevicesChanged;
            HubServices.UFeel.PlayerChanged += OnPlayerChanged;
            if (HubServices.UFeel.HasConsent || AutomatedRun.IsOn)
                ShowStartupCheckOnce();
            else
                consent.Show();
        }

        public void Stop()
        {
            if (current != this)
                return;

            HubServices.UFeel.MicrophonesChanged -= microphone.OnDevicesChanged;
            HubServices.UFeel.PlayerChanged -= OnPlayerChanged;
            microphone.Hide();
            cameraSource.Hide();
            players.Hide();
            startupCheck.Hide();
            consent.Hide();
            eyeTrackingCalibration.Stop();
            emotionCalibration.Stop();
            returnToStartupCheck = false;
            CameraCapture.Set(this, false);
            PauseGame(false);
            hands.Close();
            eyes.Close();
            current = null;
        }

        public void Tick(float deltaTime, IPointer mouse)
        {
            IHubKeys keys = HubServices.Keys;
            bool consenting = consent.IsVisible;
            if (consent.Tick(deltaTime, mouse))
            {
                ShowStartupCheckOnce();
            }
            else if (consenting)
            {
            }
            else if (keys.Down(KeyAction.CameraPanel))
            {
                cameraPanel.Toggle();
            }
            else if (keys.Down(KeyAction.EmotionCalibration))
            {
                BeginEmotionCalibration();
            }
            else if (keys.Down(KeyAction.EyeTrackingCalibration))
            {
                BeginEyeTrackingCalibration();
            }
            else if (!IsCalibrating && keys.Down(KeyAction.Microphone))
            {
                microphone.Toggle();
            }
            else if (keys.Down(KeyAction.StartupCheck))
            {
                if (startupCheck.IsVisible)
                    startupCheck.Hide();
                else
                    ShowStartupCheck();
            }

            if (returnToStartupCheck && !IsCalibrating)
            {
                returnToStartupCheck = false;
                startupCheck.Show();
            }

            CameraCapture.Set(this, cameraPanel.IsVisible || emotionCalibration.IsShown || startupCheck.IsVisible);
            HubServices.UFeel.CanChangePlayer = GameFlow.IsInHub || players.IsVisible;
            cameraPanel.Tick();
            microphone.Tick(deltaTime, mouse);
            cameraSource.Tick(deltaTime, mouse);
            players.Tick(deltaTime, mouse);
            startupCheck.Tick(deltaTime, mouse, !microphone.IsVisible && !cameraSource.IsVisible);
            eyeTrackingCalibration.Tick(deltaTime);
            emotionCalibration.Tick();
            toast.Tick(deltaTime, eyeTrackingCalibration.Hint);
            hands.Tick();
            eyes.Tick(deltaTime);
            PauseGame(consent.IsVisible || startupCheck.IsVisible || returnToStartupCheck || microphone.IsVisible || cameraSource.IsVisible || players.IsVisible);
        }

        private void PauseGame(bool paused)
        {
            if (paused == pausedTimeScale.HasValue || (paused && GameFlow.IsInHub))
                return;

            IGameClock clock = HubServices.Clock;
            float? resumed = pausedTimeScale;
            pausedTimeScale = paused ? clock.TimeScale : null;
            clock.TimeScale = resumed ?? 0f;
        }

        private void OnPlayerChanged(uint player)
        {
            if (player != 0)
                toast.ShowMessage($"{PlayerNames.Of(player)} recognized");
        }

        private void ShowStartupCheckOnce()
        {
            if (startupCheckShown)
                return;

            startupCheckShown = true;
            if (AutomatedRun.IsOn || (GameSettings.IsStartupCheckSeen && GameSettings.HideStartupCheck))
                return;

            if (!GameSettings.IsStartupCheckSeen)
                GameSettings.SetHideStartupCheck(true);

            startupCheck.Show();
        }
    }
}

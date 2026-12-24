using System;
using GameHub.Platform;
using UFeel;

namespace GameHub.Common
{
    public sealed class EyeTrackingCalibrationScreen : IEyeTrackingCalibrationPresenter
    {
        private const float PulseSpeed = 4f;
        private const string Failed = "Eye-tracking calibration failed, see the console";

        private readonly IHubUi ui;
        private readonly IEyeTrackingCalibrationView view;
        private readonly CalibrationOverlay overlay;
        private readonly CalibrationToast toast;

        private float targetX = 0.5f;
        private float targetY = 0.5f;
        private string instruction = string.Empty;
        private string status = string.Empty;
        private bool visible;
        private float time;

        public EyeTrackingCalibrationScreen(IHubUi ui, IEyeTrackingCalibrationView view, CalibrationToast toast)
        {
            this.ui = ui;
            this.view = view;
            this.toast = toast;
            overlay = new CalibrationOverlay(view);
        }

        public string? Hint
        {
            get
            {
                IUFeel ufeel = HubServices.UFeel;
                return !overlay.IsShown && ufeel.IsAvailable && !ufeel.IsEyeTrackingCalibrated && ufeel.IsEyeTrackingInUse
                    ? $"Eye tracking is not calibrated: press {ui.Bold(HubServices.Keys.Label(KeyAction.EyeTrackingCalibration))}"
                    : null;
            }
        }

        void IEyeTrackingCalibrationPresenter.Show() => visible = true;

        void IEyeTrackingCalibrationPresenter.Hide() => visible = false;

        void IEyeTrackingCalibrationPresenter.ShowTarget(float x, float y)
        {
            targetX = x;
            targetY = y;
        }

        void IEyeTrackingCalibrationPresenter.ShowInstruction(string text) => instruction = text;

        void IEyeTrackingCalibrationPresenter.ShowStatus(string text) => status = text;

        public async void Begin()
        {
            IUFeel ufeel = HubServices.UFeel;
            if (ufeel.IsEyeTrackingCalibrating)
                return;

            if (!ufeel.IsAvailable)
            {
                toast.ShowMessage(CalibrationToast.Unavailable);
                return;
            }

            try
            {
                EyeTrackingCalibrationResult outcome = await ufeel.CalibrateEyeTrackingAsync(this);
                toast.ShowMessage(outcome.Succeeded || outcome.Cancelled
                    ? outcome.Message
                    : UFeelText.EyeTrackingCalibrationFailure(outcome.Diagnostics?.FailureReason ?? EyeTrackingCalibrationFailureReason.None));
            }
            catch (Exception)
            {
                toast.ShowMessage(Failed);
                throw;
            }
        }

        public void Stop()
        {
            HubServices.UFeel.CancelEyeTrackingCalibration();
            visible = false;
            overlay.SetShown(false);
        }

        public void Tick(float deltaTime)
        {
            overlay.SetShown(visible);
            if (!overlay.IsShown)
                return;

            if (MenuKeys.Back())
            {
                HubServices.Sounds.Play(SoundCue.MenuBack);
                HubServices.UFeel.CancelEyeTrackingCalibration();
            }

            time += deltaTime;
            float pulse = 0.5f + (0.5f * MathF.Sin(time * PulseSpeed));
            view.Draw(targetX, targetY, pulse, instruction, status);
        }
    }
}

using System;
using GameHub.Platform;
using UFeel;

namespace GameHub.Common
{
    public sealed class EmotionCalibrationScreen : IEmotionCalibrationPresenter
    {
        private const string Failed = "Emotion calibration failed, see the console";
        private const string ResetDone = "Emotion calibration reset. Emotions use the general model";
        private const string ResetKeptProfile = "Emotion calibration reset, but its profile could not be deleted";
        private const string ResetFailed = "Emotion calibration reset failed, see the console";

        private readonly IHubUi ui;
        private readonly IEmotionCalibrationView view;
        private readonly CalibrationOverlay overlay;
        private readonly CalibrationToast toast;

        private string emotion = string.Empty;
        private string instruction = string.Empty;
        private string status = string.Empty;
        private float progress;
        private bool visible;
        private bool hinted;

        public EmotionCalibrationScreen(IHubUi ui, IEmotionCalibrationView view, CalibrationToast toast)
        {
            this.ui = ui;
            this.view = view;
            this.toast = toast;
            overlay = new CalibrationOverlay(view);
        }

        public bool IsShown => overlay.IsShown;

        void IEmotionCalibrationPresenter.Show() => visible = true;

        void IEmotionCalibrationPresenter.Hide() => visible = false;

        void IEmotionCalibrationPresenter.ShowEmotion(EmotionType emotion) => this.emotion = emotion.ToString();

        void IEmotionCalibrationPresenter.ShowProgress(float fraction) => progress = Math.Clamp(fraction, 0f, 1f);

        void IEmotionCalibrationPresenter.ShowInstruction(string text) => instruction = text;

        void IEmotionCalibrationPresenter.ShowStatus(string text) => status = text;

        public async void Begin()
        {
            IUFeel ufeel = HubServices.UFeel;
            if (ufeel.IsEmotionCalibrating)
                return;

            if (!ufeel.IsAvailable)
            {
                toast.ShowMessage(CalibrationToast.Unavailable);
                return;
            }

            try
            {
                EmotionCalibrationResult outcome = await ufeel.CalibrateEmotionsAsync(this);
                toast.ShowMessage(outcome.Succeeded || outcome.Cancelled
                    ? outcome.Message
                    : UFeelText.EmotionCalibrationFailure(outcome.Diagnostics?.FailureReason ?? EmotionCalibrationFailureReason.None));
            }
            catch (Exception)
            {
                toast.ShowMessage(Failed);
                throw;
            }
        }

        public void Stop()
        {
            HubServices.UFeel.CancelEmotionCalibration();
            visible = false;
            overlay.SetShown(false);
        }

        public async void Reset()
        {
            IUFeel ufeel = HubServices.UFeel;
            if (!ufeel.IsAvailable)
            {
                toast.ShowMessage(CalibrationToast.Unavailable);
                return;
            }

            try
            {
                toast.ShowMessage(await ufeel.ResetEmotionCalibrationAsync() ? ResetDone : ResetKeptProfile);
            }
            catch (Exception)
            {
                toast.ShowMessage(ResetFailed);
                throw;
            }
        }

        public void Tick()
        {
            overlay.SetShown(visible);
            if (!overlay.IsShown)
            {
                ShowHintOnce();
                return;
            }

            if (MenuKeys.Back())
            {
                HubServices.Sounds.Play(SoundCue.MenuBack);
                HubServices.UFeel.CancelEmotionCalibration();
            }

            view.Draw(emotion, instruction, status, progress);
        }

        private void ShowHintOnce()
        {
            IUFeel ufeel = HubServices.UFeel;
            if (hinted || toast.IsShowingMessage || !ufeel.IsAvailable || ufeel.IsEmotionCalibrated || !ufeel.IsEmotionInUse)
                return;

            hinted = true;
            string key = ui.Bold(HubServices.Keys.Label(KeyAction.EmotionCalibration));
            toast.ShowMessage($"Emotions use the general model: press {key} to calibrate them to your face");
        }
    }
}

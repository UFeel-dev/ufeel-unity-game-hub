using GameHub.Platform;

namespace GameHub.Common
{
    public sealed class CalibrationOverlay
    {
        private readonly ICalibrationView view;

        private float pausedTimeScale = 1f;

        public CalibrationOverlay(ICalibrationView view)
        {
            this.view = view;
            view.SetVisible(false);
        }

        public bool IsShown { get; private set; }

        public void SetShown(bool shown)
        {
            if (shown == IsShown)
                return;

            IsShown = shown;
            view.SetVisible(shown);
            IGameClock clock = HubServices.Clock;
            if (shown)
            {
                pausedTimeScale = clock.TimeScale;
                clock.TimeScale = 0f;
                UiFocus.Capture(this);
            }
            else
            {
                clock.TimeScale = pausedTimeScale;
                UiFocus.Release(this);
            }
        }
    }
}

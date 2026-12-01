using System;
using GameHub.Platform;
using UFeel;

namespace GameHub.Common
{
    public sealed class GazeMenuInput
    {
        private const float CloseSeconds = 0.7f;
        private const float RowDwellSeconds = 1f;

        private readonly GazeDwell look = new();

        private float closedTime;
        private bool confirmed;
        private int dwellRow = -1;
        private float dwellTime;

        public int Direction => look.Direction;

        public float StepProgress => Math.Max(look.Progress, dwellRow >= 0 && dwellTime < RowDwellSeconds ? dwellTime / RowDwellSeconds : 0f);

        public float ConfirmProgress => confirmed ? 0f : Math.Clamp(closedTime / CloseSeconds, 0f, 1f);

        /// <param name="rows">Rows the calibrated gaze selects by looking at them, which also corrects the eye-tracking drift.</param>
        public GazeAction Tick(float deltaTime, IGazeRows? rows = null)
        {
            IUFeel ufeel = HubServices.UFeel;
            EyeTrackingResult gaze = ufeel.EyeTracking;
            if (gaze.AreEyesClosed)
                return TickClosed(deltaTime);

            closedTime = 0f;
            confirmed = false;
            if (rows != null)
                TickRowDwell(ufeel, gaze, rows, deltaTime);

            return look.Tick(GazeInput.HorizontalDirection(), deltaTime) switch
            {
                < 0 => GazeAction.Previous,
                > 0 => GazeAction.Next,
                _ => GazeAction.None,
            };
        }

        public void Reset()
        {
            look.Reset();
            closedTime = 0f;
            confirmed = false;
            dwellRow = -1;
            dwellTime = 0f;
        }

        private void TickRowDwell(IUFeel ufeel, EyeTrackingResult gaze, IGazeRows rows, float deltaTime)
        {
            int row = ufeel.IsEyeTrackingCalibrated && gaze.IsValid ? rows.RowAt(gaze.EstimatedX, gaze.EstimatedY) : -1;
            if (row != dwellRow)
            {
                dwellRow = row;
                dwellTime = 0f;
                return;
            }

            if (row < 0 || dwellTime >= RowDwellSeconds)
                return;

            dwellTime += deltaTime;
            if (dwellTime < RowDwellSeconds)
                return;

            if (rows.Selected != row)
                HubServices.Sounds.Play(SoundCue.MenuMove);

            rows.SelectRow(row);
            (float x, float y) = rows.RowCenter(row);
            ufeel.CorrectEyeTrackingDrift(x, y);
        }

        private GazeAction TickClosed(float deltaTime)
        {
            if (confirmed)
                return GazeAction.None;

            closedTime += deltaTime;
            if (closedTime < CloseSeconds)
                return GazeAction.None;

            confirmed = true;
            look.Reset();
            return GazeAction.Confirm;
        }
    }
}

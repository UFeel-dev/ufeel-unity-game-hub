using UFeel;
using UnityEngine;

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

        public float StepProgress => Mathf.Max(look.Progress, dwellRow >= 0 && dwellTime < RowDwellSeconds ? dwellTime / RowDwellSeconds : 0f);

        public float ConfirmProgress => confirmed ? 0f : Mathf.Clamp01(closedTime / CloseSeconds);

        /// <param name="list">Rows the calibrated gaze selects by looking at them, which also corrects the eye-tracking drift.</param>
        public GazeAction Tick(float deltaTime, MenuList? list = null)
        {
            if (UFeelAPI.EyeTracking.IsBlinking)
                return TickClosed(deltaTime);

            closedTime = 0f;
            confirmed = false;
            if (list != null)
                TickRowDwell(list, deltaTime);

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

        private static int RowLookedAt(MenuList list)
        {
            if (!UFeelAPI.EyeTracking.IsCalibrated)
                return -1;

            EyeTrackingResult gaze = UFeelAPI.EyeTracking.Current;
            return gaze.IsValid ? list.RowAt(new Vector2(gaze.EstimatedX, gaze.EstimatedY)) : -1;
        }

        private void TickRowDwell(MenuList list, float deltaTime)
        {
            int row = RowLookedAt(list);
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

            if (list.Selected != row)
                GameSounds.Play(SoundCue.MenuMove);

            list.Select(row);
            UFeelAPI.EyeTracking.CorrectDrift(list.RowCenter(row));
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

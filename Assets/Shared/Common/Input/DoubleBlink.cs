using System;

namespace GameHub.Common
{
    public sealed class DoubleBlink
    {
        public const float ShutOpenness = 0.55f;
        public const float ReopenRise = 0.15f;
        public const float GapSeconds = 0.6f;
        public const float BlinkSeconds = 0.5f;

        private bool shut;
        private float highest;
        private float lowest;
        private float shutTime;
        private float sinceLowest;
        private float sinceBlink;
        private int blinks;

        public void Reset()
        {
            shut = false;
            highest = 0f;
            blinks = 0;
        }

        /// <summary>Returns true once, when the eyes reopen from the second blink.</summary>
        public bool Tick(float openness, float deltaTime)
        {
            sinceBlink += deltaTime;
            if (!shut)
            {
                highest = Math.Max(highest, openness);
                if (openness >= ShutOpenness || openness >= highest - ReopenRise)
                    return false;

                shut = true;
                shutTime = 0f;
                lowest = openness;
                sinceLowest = 0f;
                return false;
            }

            shutTime += deltaTime;
            sinceLowest += deltaTime;
            if (openness < lowest)
            {
                lowest = openness;
                sinceLowest = 0f;
            }

            if (openness <= lowest + ReopenRise)
                return false;

            shut = false;
            highest = openness;
            if (shutTime > BlinkSeconds)
            {
                blinks = 0;
                return false;
            }

            blinks = sinceBlink - sinceLowest < GapSeconds ? blinks + 1 : 1;
            sinceBlink = sinceLowest;
            return blinks == 2;
        }
    }
}

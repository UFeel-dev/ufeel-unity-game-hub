using System;
using UnityEngine;

namespace GameHub.RhythmGame
{
    public sealed class DspClock
    {
        private const double MaxExtrapolation = 0.05;

        private double lastDsp;
        private double lastRealtime;
        private double smoothed;

        public double Now
        {
            get
            {
                double dsp = AudioSettings.dspTime;
                double realtime = Time.realtimeSinceStartupAsDouble;
                if (dsp < lastDsp)
                    smoothed = dsp;
                if (dsp != lastDsp)
                {
                    lastDsp = dsp;
                    lastRealtime = realtime;
                }

                smoothed = Math.Max(smoothed, lastDsp + Math.Min(realtime - lastRealtime, MaxExtrapolation));
                return smoothed;
            }
        }
    }
}

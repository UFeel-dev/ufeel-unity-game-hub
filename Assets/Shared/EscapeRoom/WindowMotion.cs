using System;

namespace GameHub.EscapeRoom
{
    public sealed class WindowMotion
    {
        private const float OpenAngle = 65f;
        private const float SwayAngle = 5f;
        private const float SwaySpeed = 1.4f;
        private const float CasementSeconds = 0.9f;
        private const float ShutterDelay = 1.1f;
        private const float ShutterSeconds = 1.8f;

        private float swayTime;
        private float closingTime;
        private bool isClosing;

        public bool AreCasementsShut => isClosing && closingTime >= CasementSeconds;

        public float ShutterTravel
        {
            get
            {
                float part = Math.Clamp((closingTime - ShutterDelay) / ShutterSeconds, 0f, 1f);
                return part * part * (3f - (2f * part));
            }
        }

        public void Tick(float deltaTime)
        {
            if (isClosing)
                closingTime += deltaTime;
            else
                swayTime += deltaTime;
        }

        public void Close() => isClosing = true;

        public float CasementAngle(float phase)
        {
            float part = Math.Min(closingTime / CasementSeconds, 1f);
            return (OpenAngle + (SwayAngle * MathF.Sin((swayTime * SwaySpeed) + phase))) * (1f - (part * part));
        }
    }
}

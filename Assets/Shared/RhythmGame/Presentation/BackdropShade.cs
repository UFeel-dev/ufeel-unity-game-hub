using System;
using GameHub.Common;

namespace GameHub.RhythmGame
{
    public sealed class BackdropShade
    {
        private const float MenuDim = 0.72f;
        private const float PlayDim = 0.5f;
        private const float MonitorDim = 0.97f;
        private const float DimSpeed = 3f;
        private const float VignetteAlpha = 0.7f;
        private const float TintShare = 0.12f;
        private const float TintPulse = 0.08f;
        private const float FlashBase = 0.35f;
        private const float FlashPulse = 0.25f;
        private const float MonitorFlash = 0.35f;

        private float dim = MenuDim;

        public RhythmSkin Skin { get; set; }

        public bool IsPlaying { get; set; }

        public Rgba Dim => UiPalette.Backdrop.WithAlpha(dim);

        public Rgba Vignette { get; private set; } = Rgba.Transparent;

        public Rgba Flash { get; private set; } = Rgba.Transparent;

        public void Tick(float deltaTime, Rgba tint, float pulse, float flash)
        {
            bool monitor = Skin == RhythmSkin.Monitor;
            float playDim = IsPlaying ? PlayDim : MenuDim;
            float target = monitor ? MonitorDim : playDim;
            dim += Math.Clamp(target - dim, -deltaTime * DimSpeed, deltaTime * DimSpeed);
            Vignette = UiPalette.Backdrop.Lerp(tint, TintShare + (TintPulse * pulse)).WithAlpha(VignetteAlpha);
            Flash = tint.WithAlpha(flash * (FlashBase + (FlashPulse * pulse)) * (monitor ? MonitorFlash : 1f));
        }
    }
}

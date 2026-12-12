using GameHub.Common;
using UnityEngine;
using UnityEngine.UI;

namespace GameHub.RhythmGame
{
    public sealed class BackdropView
    {
        private const float MenuDim = 0.72f;
        private const float PlayDim = 0.5f;
        private const float MonitorMenuDim = 0.97f;
        private const float MonitorPlayDim = 0.97f;
        private const float DimSpeed = 3f;
        private const float VignetteAlpha = 0.7f;
        private const float TintShare = 0.12f;
        private const float TintPulse = 0.08f;
        private const float FlashBase = 0.35f;
        private const float FlashPulse = 0.25f;
        private const float MonitorFlash = 0.35f;

        private readonly Image dim;
        private readonly Image vignette;
        private readonly Image flash;

        private bool playing;

        public BackdropView(Transform parent, SpriteLibrary sprites)
        {
            dim = UiKit.NewImage("Dim", parent, sprites.Solid, Theme.Fade(Theme.Backdrop, MenuDim));
            UiLayout.Stretch(dim.rectTransform);
            vignette = UiKit.NewImage("Vignette", parent, sprites.Vignette, Color.clear);
            UiLayout.Stretch(vignette.rectTransform);
            flash = UiKit.NewImage("Flash", parent, sprites.Vignette, Color.clear);
            UiLayout.Stretch(flash.rectTransform);
        }

        public RhythmSkin Skin { get; set; }

        public void SetPlaying(bool value)
        {
            playing = value;
        }

        public void Tick(float deltaTime, Color tint, float pulse, float flashIntensity)
        {
            bool monitor = Skin == RhythmSkin.Monitor;
            float targetDim = playing ? (monitor ? MonitorPlayDim : PlayDim) : (monitor ? MonitorMenuDim : MenuDim);
            float alpha = Mathf.MoveTowards(dim.color.a, targetDim, deltaTime * DimSpeed);
            dim.color = Theme.Fade(Theme.Backdrop, alpha);
            vignette.color = Theme.Fade(Color.Lerp(Theme.Backdrop, tint, TintShare + (TintPulse * pulse)), VignetteAlpha);
            float strength = flashIntensity * (FlashBase + (FlashPulse * pulse)) * (monitor ? MonitorFlash : 1f);
            flash.color = Theme.Fade(tint, strength);
        }
    }
}

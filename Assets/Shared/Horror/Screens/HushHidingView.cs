using System.Numerics;
using GameHub.Common;

namespace GameHub.Horror
{
    public sealed class HushHidingView
    {
        private const int SlatCount = 7;
        private const float GapShare = 0.22f;
        private const float BarWidth = 360f;
        private const float BarHeight = 6f;
        private const float BarBottom = 70f;
        private const float BarGap = 12f;
        private const float EyesTime = 0.4f;
        private const float EyesShade = 0.97f;

        private static readonly Rgba Wood = new(0.03f, 0.02f, 0.015f);

        private readonly IUiLayer layer;
        private readonly IUiBox[] slats = new IUiBox[SlatCount];
        private readonly IUiBox track;
        private readonly IUiBox exposureTrack;
        private readonly IUiBox progress;
        private readonly IUiBox exposure;
        private readonly IUiBox eyes;
        private Vector2 laidOut;
        private Vector2 barOrigin;
        private float eyesShade;

        public HushHidingView(IUiLayers layers)
        {
            layer = layers.Layer("HushHiding", UiLayerOrder.Target);
            for (int i = 0; i < SlatCount; i++)
                slats[i] = layer.Solid(default, Wood);

            UiSkin skin = UiSkin.Hush;
            track = layer.Rounded(default, new Rgba(skin.InkDim, 0.18f), BarHeight / 2f);
            exposureTrack = layer.Rounded(default, new Rgba(UiPalette.Danger, 0.14f), BarHeight / 2f);
            progress = layer.Rounded(default, skin.Accent, BarHeight / 2f);
            exposure = layer.Rounded(default, UiPalette.Danger, BarHeight / 2f);
            eyes = layer.Solid(default, new Rgba(0f, 0f, 0f, 0f));
            ShowHiding(false);
            eyes.Visible = false;
        }

        public void Update(MeditationSession? hiding, bool eyesClosed, float deltaTime)
        {
            Layout();
            bool shown = hiding != null;
            ShowHiding(shown);
            if (hiding != null)
            {
                progress.Rect = new UiRect(barOrigin, new Vector2(BarWidth * hiding.Progress, BarHeight));
                exposure.Rect = new UiRect(barOrigin + new Vector2(0f, BarGap), new Vector2(BarWidth * hiding.Exposure, BarHeight));
                progress.Visible = hiding.Progress > 0f;
                exposure.Visible = hiding.Exposure > 0f;
            }

            eyesShade = HorrorMath.Approach(eyesShade, shown && eyesClosed ? EyesShade : 0f, EyesTime, deltaTime);
            eyes.Visible = eyesShade > 0.01f;
            eyes.Color = new Rgba(0f, 0f, 0f, eyesShade);
        }

        public void Close() => layer.Close();

        private void ShowHiding(bool shown)
        {
            foreach (IUiBox slat in slats)
                slat.Visible = shown;

            track.Visible = shown;
            exposureTrack.Visible = shown;
            progress.Visible = shown;
            exposure.Visible = shown;
        }

        private void Layout()
        {
            Vector2 size = layer.Size;
            if (size == laidOut)
                return;

            laidOut = size;
            float band = size.Y / SlatCount;
            for (int i = 0; i < SlatCount; i++)
                slats[i].Rect = new UiRect(0f, (i * band) + (band * GapShare), size.X, band * (1f - GapShare));

            barOrigin = new Vector2((size.X - BarWidth) / 2f, size.Y - BarBottom);
            track.Rect = new UiRect(barOrigin, new Vector2(BarWidth, BarHeight));
            exposureTrack.Rect = new UiRect(barOrigin + new Vector2(0f, BarGap), new Vector2(BarWidth, BarHeight));
            eyes.Rect = new UiRect(Vector2.Zero, size);
        }
    }
}

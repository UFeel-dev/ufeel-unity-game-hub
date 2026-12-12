using GameHub.Common;

namespace GameHub.Horror
{
    public static class HushColors
    {
        public static readonly Rgba Afraid = new(1f, 0.55f, 0.2f);
        public static readonly Rgba Amused = new(0.55f, 0.6f, 1f);

        public static Rgba Heat(AffectMood mood)
        {
            return mood switch
            {
                AffectMood.Uneasy => new Rgba(1f, 0.6f, 0.32f),
                AffectMood.Afraid => new Rgba(1f, 0.44f, 0.22f),
                AffectMood.Panicked => UiPalette.Danger,
                _ => UiSkin.Hush.Accent,
            };
        }

        public static Rgba Mood(AffectMood mood)
        {
            return mood switch
            {
                AffectMood.Calm => UiPalette.Accent,
                AffectMood.Bored => UiPalette.TextDim,
                AffectMood.Uneasy => UiPalette.Warning,
                AffectMood.Afraid => Afraid,
                AffectMood.Panicked => UiPalette.Danger,
                _ => Amused,
            };
        }
    }
}

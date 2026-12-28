using GameHub.Horror;

internal static class HorrorSignals
{
    public const float Step = 0.1f;

    public static readonly FaceReading NeutralFace = new(0f, 0f, 0f, 0f, 0f, 0f);

    public static FaceReading Face(float valence, float arousal) => new(0f, 0f, 0f, 0f, 0f, 0f, valence, arousal);

    public static AffectSample Heart(float bpm, FaceReading? face = null) => new(bpm, null, face, -1f, false);

    public static AffectSample FaceOnly(FaceReading face) => new(null, null, face, -1f, false);

    public static AffectState Run(AffectModel model, AffectSample sample, float seconds)
    {
        AffectState state = model.State;
        for (float t = 0f; t < seconds; t += Step)
            state = model.Update(sample, Step);
        return state;
    }

    public static AffectState Affect(float arousal, AffectMood mood = AffectMood.Calm, float trend = 0f)
    {
        return new AffectState(arousal, 0f, trend, 1f, mood, arousal, null, 0f);
    }
}

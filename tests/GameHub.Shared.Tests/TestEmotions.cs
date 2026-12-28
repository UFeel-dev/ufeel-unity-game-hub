using UFeel;

namespace GameHub.Shared.Tests;

public static class TestEmotions
{
    public static EmotionResult Felt(EmotionType emotion)
    {
        Dictionary<string, float> scores = new() { [emotion.ToString()] = 1f };
        return new EmotionResult(EmotionStatus.Valid, scores, scores);
    }
}

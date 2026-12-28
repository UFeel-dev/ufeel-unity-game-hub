using UFeel;

namespace GameHub.Shared.Tests;

public static class TestBodies
{
    public static BodyTrackingResult None => BodyTrackingResult.Unavailable(BodyTrackingStatus.BodyUnavailable);

    public static BodyTrackingResult Of(float left, float right, float visibility = 1f, BodyFeedback feedback = BodyFeedback.None)
    {
        BodyPoint[] landmarks = Enumerable.Repeat(new BodyPoint(0.5f, 0.5f, 0f, 1f), BodyLandmark.Count).ToArray();
        return new BodyTrackingResult(BodyTrackingStatus.Valid, new Body(1f, new FaceBox(0.3f, 0.1f, 0.4f, 0.8f), landmarks, landmarks, 0.5f, 0.5f, 0f, new BodyArm(left, 0f, visibility), new BodyArm(right, 0f, visibility), feedback, 1f));
    }
}

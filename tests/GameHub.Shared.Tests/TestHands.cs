using UFeel;

namespace GameHub.Shared.Tests;

public static class TestHands
{
    public static HandTrackingResult None => HandTrackingResult.Unavailable(HandTrackingStatus.HandUnavailable);

    public static HandTrackingResult Of(params Hand[] hands) => new(HandTrackingStatus.Valid, hands);

    public static Hand Hand(int id = 1, float x = 0.5f, float y = 0.5f, HandGesture gesture = HandGesture.None, float pinch = 0f, bool pinching = false, uint pinches = 0, HandSwipe swipe = HandSwipe.None, uint swipes = 0, HandFeedback feedback = HandFeedback.None, float speedX = 0f)
    {
        HandPoint[] landmarks = Enumerable.Range(0, HandLandmark.Count).Select(i => new HandPoint(0.4f + (0.01f * i), 0.7f - (0.015f * i), 0f)).ToArray();
        return new Hand(id, Handedness.Right, 1f, 1f, new FaceBox(0.4f, 0.4f, 0.2f, 0.3f), landmarks, landmarks, x, y, speedX, 0f, gesture, 1f, HandFingers.None, new float[5], pinch, pinching, pinches, swipe, swipes, feedback, 1f);
    }
}

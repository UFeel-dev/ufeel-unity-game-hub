using GameHub.Common;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class PointerPickTests
{
    private readonly FakeServices services = new();
    private readonly PointerPick pick = new(60f);

    [Fact]
    public void TheMouseHasToTouchTheItem()
    {
        pick.Clear();
        pick.Offer(0, 5f);
        Assert.Equal(-1, pick.Index);

        pick.Offer(1, 0f);
        pick.Offer(2, 0f);
        Assert.Equal(1, pick.Index);
    }

    [Fact]
    public void AHandPicksTheNearestItemInReach()
    {
        WakeHand();
        pick.Clear();
        pick.Offer(0, 61f);
        Assert.Equal(-1, pick.Index);

        pick.Offer(1, 40f);
        pick.Offer(2, 12f);
        pick.Offer(3, 30f);
        Assert.Equal(2, pick.Index);
    }

    private void WakeHand()
    {
        HandControl.Require(this);
        for (int i = 0; i < 30; i++)
        {
            services.Clock.Frame++;
            services.Clock.UnscaledTime += 1f / 30f;
            services.UFeel.HandTracking = TestHands.Of(TestHands.Hand(gesture: HandGesture.OpenPalm));
            HandControl.Listen();
            _ = HandControl.Current;
        }
    }
}

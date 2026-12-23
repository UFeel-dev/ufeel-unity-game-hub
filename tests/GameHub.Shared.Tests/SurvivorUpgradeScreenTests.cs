using System.Numerics;
using GameHub.Common;
using GameHub.Platform;
using GameHub.Survivor;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public class SurvivorUpgradeScreenTests
{
    private const float Step = 1f / 60f;

    private readonly FakeServices services = new();
    private readonly FakeSurvivorUiBackend backend = new();

    [Fact]
    public void TheCardUnderAStillMouseIsSelectedAtOnce()
    {
        backend.Pointer.Screen = new Vector2(1360f, 420f);
        SurvivorUpgradeScreen screen = Open();
        screen.Tick(Step);
        Assert.Equal(2, screen.ConfirmSelection());
    }

    [Fact]
    public void NothingIsSelectedWhenTheMouseIsElsewhere()
    {
        backend.Pointer.Screen = new Vector2(5f, 1070f);
        SurvivorUpgradeScreen screen = Open();
        screen.Tick(Step);
        Assert.Null(screen.ConfirmSelection());
    }

    [Fact]
    public void AStillMouseDoesNotUndoAVoicePick()
    {
        backend.Pointer.Screen = new Vector2(1360f, 420f);
        SurvivorUpgradeScreen screen = Open();
        screen.Tick(Step);
        screen.HandleVoice(new[] { "card0" }, "choose");
        screen.Tick(Step);
        Assert.Equal(0, screen.ConfirmSelection());
    }

    [Fact]
    public void ReturningToTheMouseSelectsTheCardUnderIt()
    {
        backend.Pointer.Screen = new Vector2(1360f, 420f);
        SurvivorUpgradeScreen screen = Open();
        screen.Tick(Step);
        Press(screen, MenuKey.Tab);
        Press(screen, MenuKey.Left);
        Assert.Equal(1, screen.ConfirmSelection());
        Press(screen, MenuKey.Tab);
        Assert.Equal(2, screen.ConfirmSelection());
    }

    private void Press(SurvivorUpgradeScreen screen, MenuKey key)
    {
        services.Keys.Down.Add(key);
        screen.Tick(Step);
        services.Keys.Down.Remove(key);
        screen.Tick(Step);
    }

    private SurvivorUpgradeScreen Open()
    {
        SurvivorWorld world = new(seed: 1);
        SurvivorUpgradeCard[] cards = SurvivorUpgrades.All.Take(3)
            .Select((upgrade, index) => new SurvivorUpgradeCard(upgrade, $"card{index}", new[] { upgrade.DisplayName }, 0))
            .ToArray();
        SurvivorStatsSnapshot stats = new(3, 3, 2, 0, 0, 0, Array.Empty<(SurvivorStat, float)>(), Array.Empty<SurvivorSpellLine>());
        return new SurvivorUpgradeScreen(backend, world.Sounds, cards, 2, "choose", stats);
    }
}

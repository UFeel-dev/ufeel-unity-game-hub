using GameHub.Survivor;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public class SurvivorSimulationTests
{
    private const float Step = 1f / 60f;

    private FakeServices services = new();

    [Fact]
    public void TheGameStartsOnItsMenu()
    {
        FakeSurvivorUi ui = new();
        SurvivorWorld world = new(seed: 1);
        SurvivorGameManager game = world.Add(new SurvivorGameManager(new SurvivorLaunch(Array.Empty<string>(), false, false), ui));
        Tick(world, 0.5f);
        Assert.True(game.Processing);
        Assert.False(game.IsPlaying);
        Assert.NotEmpty(ui.Opened);
    }

    [Fact]
    public void TheBotSurvivesFiveMinutesAndLevelsUp()
    {
        SurvivorGameManager game = Simulate(300f, seed: 7);
        Assert.True(game.SurvivalTime >= 300f, $"died at {game.SurvivalTime:0}s");
        Assert.True(game.Level >= 6, $"level {game.Level} at {game.SurvivalTime:0}s with {game.Kills} kills");
    }

    [Fact]
    public void TheSameSeedPlaysTheSameRun()
    {
        SurvivorGameManager first = Simulate(60f, seed: 3);
        SurvivorGameManager second = Simulate(60f, seed: 3);
        Assert.Equal(first.Kills, second.Kills);
        Assert.Equal(first.Level, second.Level);
        Assert.Equal(first.Player.Position, second.Player.Position);
    }

    private SurvivorGameManager Simulate(float seconds, int seed)
    {
        services = new FakeServices();
        SurvivorWorld world = new(seed: seed);
        SurvivorGameManager game = world.Add(new SurvivorGameManager(new SurvivorLaunch(new[] { "--survivor-sim" }, false, false), new FakeSurvivorUi()));
        Tick(world, Step);
        Assert.True(game.Processing);
        for (int i = 0; i < seconds * 600f && game.SurvivalTime < seconds && game.PlayerHealth.CurrentHealth > 0; i++)
            Tick(world, Step);

        return game;
    }

    private void Tick(SurvivorWorld world, float seconds)
    {
        for (float elapsed = 0f; elapsed < seconds; elapsed += Step)
        {
            float scaled = Step * services.Clock.TimeScale;
            services.Clock.UnscaledTime += Step;
            services.Clock.ScaledTime += scaled;
            services.Clock.Frame++;
            world.Tick(scaled, Step);
        }
    }
}

using GameHub.Survivor;

namespace GameHub.Shared.Tests;

public class SurvivorWorldTests
{
    [Fact]
    public void AnEntityCanClearTheWorldDuringItsTick()
    {
        SurvivorWorld world = new(null, null, 1);
        Probe first = world.Add(new Probe());
        world.Add(new Clearer());
        Probe last = world.Add(new Probe());

        world.Tick(0.1f, 0.1f);

        Assert.Equal(1, first.Ticks);
        Assert.Equal(0, last.Ticks);
        Assert.Single(world.Entities);
    }

    [Fact]
    public void EntitiesAddedDuringATickStartOnTheNextOne()
    {
        SurvivorWorld world = new(null, null, 1);
        Spawner spawner = world.Add(new Spawner());

        world.Tick(0.1f, 0.1f);
        world.Tick(0.1f, 0.1f);

        Assert.Equal(1, spawner.Spawned!.Ticks);
    }

    private sealed class Probe : SurvivorEntity
    {
        public int Ticks { get; private set; }

        public override void Tick(float deltaTime) => Ticks++;
    }

    private sealed class Clearer : SurvivorEntity
    {
        public override void Tick(float deltaTime) => World.Clear(entity => entity != this);
    }

    private sealed class Spawner : SurvivorEntity
    {
        public Probe? Spawned { get; private set; }

        public override void Tick(float deltaTime) => Spawned ??= World.Add(new Probe());
    }
}

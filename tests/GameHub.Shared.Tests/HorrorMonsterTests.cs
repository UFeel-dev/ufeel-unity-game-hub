using System.Numerics;
using GameHub.Horror;

public sealed class HorrorMonsterTests
{
    private static readonly Vector3[] Points = { new(0f, 0f, 0f), new(10f, 0f, 0f), new(10f, 0f, 10f) };

    [Fact]
    public void ADormantMonsterIgnoresThePlayer()
    {
        MonsterBrain brain = new(Points, new Random(1));

        Assert.False(brain.Update(Senses(new(0f, 0f, 0f), new(0.5f, 0f, 0f), true), 1f, 0.1f));
        Assert.Equal(MonsterState.Dormant, brain.State);
        Assert.Equal(0f, brain.Speed);
    }

    [Fact]
    public void ALoudHeartIsHeardFromFurther()
    {
        Vector3 monster = new(0f, 0f, 0f);
        Vector3 player = new(8f, 0f, 0f);

        MonsterBrain calm = Awake();
        calm.Update(Senses(monster, player, false, hearing: 4f), 0f, 0.1f);
        Assert.Equal(MonsterState.Roam, calm.State);

        MonsterBrain scared = Awake();
        scared.Update(Senses(monster, player, false, hearing: 10f), 0f, 0.1f);
        Assert.Equal(MonsterState.Investigate, scared.State);
        Assert.Equal(player, scared.Target);
    }

    [Fact]
    public void SightStartsAChaseWhoseSpeedFollowsFear()
    {
        MonsterBrain brain = Awake();
        brain.Update(Senses(new(0f, 0f, 0f), new(6f, 0f, 0f), true), 0f, 0.1f);
        Assert.Equal(MonsterState.Chase, brain.State);
        Assert.Equal(MonsterBrain.SlowestChase, brain.Speed);

        brain.Update(Senses(new(0f, 0f, 0f), new(6f, 0f, 0f), true), 1f, 0.1f);
        Assert.Equal(MonsterBrain.FastestChase, brain.Speed);
    }

    [Fact]
    public void ALostChaseTurnsIntoASearch()
    {
        MonsterBrain brain = Awake();
        Vector3 seenAt = new(6f, 0f, 0f);
        brain.Update(Senses(new(0f, 0f, 0f), seenAt, true), 0f, 0.1f);
        for (float t = 0f; t < MonsterBrain.LoseTime + 0.2f; t += 0.1f)
            brain.Update(Senses(new(0f, 0f, 0f), new(20f, 0f, 20f), false), 0f, 0.1f);

        Assert.Equal(MonsterState.Investigate, brain.State);
        Assert.Equal(seenAt, brain.Target);

        brain.Update(Senses(seenAt, new(20f, 0f, 20f), false), 0f, 0.1f);
        Assert.Equal(MonsterState.Search, brain.State);
    }

    [Fact]
    public void CatchingThePlayerSendsTheMonsterAway()
    {
        MonsterBrain brain = Awake();

        Assert.True(brain.Update(Senses(new(0f, 0f, 0f), new(1f, 0f, 0f), true), 0f, 0.1f));
        Assert.Equal(MonsterState.Retreat, brain.State);
        Assert.Equal(new Vector3(10f, 0f, 10f), brain.Target);
        Assert.False(brain.Update(Senses(new(0f, 0f, 0f), new(1f, 0f, 0f), true), 0f, 0.1f));
    }

    [Fact]
    public void AConcealedPlayerIsSafeEvenNextToTheMonster()
    {
        MonsterBrain brain = Awake();
        brain.Alert(new Vector3(1f, 0f, 0f));

        Assert.False(brain.Update(Senses(new(0f, 0f, 0f), new(1f, 0f, 0f), true, concealed: true), 1f, 0.1f));
        Assert.Equal(MonsterState.Investigate, brain.State);
    }

    [Fact]
    public void HeightDoesNotCountInDistances()
    {
        Assert.Equal(5f, MonsterBrain.FlatDistance(new Vector3(0f, 0f, 0f), new Vector3(3f, 1.6f, 4f)), 3);
    }

    private static MonsterBrain Awake()
    {
        MonsterBrain brain = new(Points, new Random(1));
        brain.Wake();
        return brain;
    }

    private static MonsterSenses Senses(Vector3 monster, Vector3 player, bool canSee, float hearing = 0f, bool concealed = false)
    {
        return new MonsterSenses(monster, player, canSee, concealed, hearing);
    }
}

using GameHub.Survivor;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public class SurvivorCatalogTests
{
    private readonly FakeServices services = new();

    public static TheoryData<string> SceneNames()
    {
        TheoryData<string> names = new();
        foreach (var method in typeof(SurvivorScenes).GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static))
            names.Add(method.Name);

        return names;
    }

    [Fact]
    public void IdsAreUnique()
    {
        AssertUnique(SurvivorSpells.All.Select(spell => spell.Id));
        AssertUnique(SurvivorEnemies.All.Concat(SurvivorEnemies.Summoned).Select(enemy => enemy.Id));
        AssertUnique(SurvivorStages.All.Select(stage => stage.Id));
        AssertUnique(SurvivorCues.All.Select(cue => cue.Id));
    }

    [Fact]
    public void StagesAndEnemiesValidate()
    {
        foreach (SurvivorStageDefinition stage in SurvivorStages.All)
            Assert.Null(stage.ValidationError());

        foreach (SurvivorEnemyDefinition enemy in SurvivorEnemies.All.Concat(SurvivorEnemies.Summoned))
            Assert.Null(enemy.ValidationError());
    }

    [Fact]
    public void SpellEffectsValidate()
    {
        foreach (SurvivorSpellDefinition spell in SurvivorSpells.All.Concat(SurvivorEvolutions.All.Select(evolution => evolution.Evolved!)))
            Assert.True(spell.Effect?.ValidationError() == null, $"{spell.Id}: {spell.Effect?.ValidationError()}");
    }

    [Fact]
    public void SpellCuesExist()
    {
        HashSet<string> cues = SurvivorCues.All.Select(cue => cue.Id).ToHashSet();
        foreach (SurvivorSpellDefinition spell in SurvivorSpells.All)
        {
            Assert.Contains(spell.CastCue, cues);
            if (spell.ImpactCue.Length > 0)
                Assert.Contains(spell.ImpactCue, cues);
        }
    }

    [Fact]
    public void EverySoundHasACue()
    {
        HashSet<string> cues = SurvivorCues.All.Select(cue => cue.Id).ToHashSet();
        foreach (SurvivorSound sound in Enum.GetValues<SurvivorSound>())
            Assert.Contains(sound.ToString(), cues);
    }

    [Fact]
    public void UpgradesBuild()
    {
        Assert.Null(Record.Exception(() => new SurvivorUpgradeController(SurvivorUpgrades.All, Array.Empty<SurvivorUpgradeDefinition>(), new SurvivorRandom(1))));
    }

    [Theory]
    [MemberData(nameof(SceneNames))]
    public void ScenesBuildFreshEntities(string name)
    {
        var factory = typeof(SurvivorScenes).GetMethod(name)!;
        object first = factory.Invoke(null, null)!;
        object second = factory.Invoke(null, null)!;
        Assert.NotSame(first, second);
        SurvivorEntity entity = Assert.IsAssignableFrom<SurvivorEntity>(first);
        if (entity.Visual != null)
            Assert.NotSame(entity.Visual, ((SurvivorEntity)second).Visual);
    }

    [Theory]
    [MemberData(nameof(SceneNames))]
    public void ScenePolygonsAreSimple(string name)
    {
        var entity = (SurvivorEntity)typeof(SurvivorScenes).GetMethod(name)!.Invoke(null, null)!;
        foreach (SurvivorPart part in Parts(entity.Visual))
        {
            if (part.Shape is SurvivorPolygonShape polygon)
                Assert.True(IsSimple(polygon.Points), $"{name}/{part.Name} crosses itself");
        }
    }

    private static IEnumerable<SurvivorPart> Parts(SurvivorPart? root)
    {
        if (root == null)
            yield break;

        yield return root;
        foreach (SurvivorPart child in root.Children)
        {
            foreach (SurvivorPart part in Parts(child))
                yield return part;
        }
    }

    private static bool IsSimple(IReadOnlyList<System.Numerics.Vector2> points)
    {
        int count = points.Count;
        for (int i = 0; i < count; i++)
        {
            for (int j = i + 2; j < count; j++)
            {
                if (i == 0 && j == count - 1)
                    continue;

                if (Cross(points[i], points[(i + 1) % count], points[j], points[(j + 1) % count]))
                    return false;
            }
        }

        return true;
    }

    private static bool Cross(System.Numerics.Vector2 a, System.Numerics.Vector2 b, System.Numerics.Vector2 c, System.Numerics.Vector2 d)
    {
        float Side(System.Numerics.Vector2 p, System.Numerics.Vector2 q, System.Numerics.Vector2 r) => ((q.X - p.X) * (r.Y - p.Y)) - ((q.Y - p.Y) * (r.X - p.X));
        float d1 = Side(c, d, a), d2 = Side(c, d, b), d3 = Side(a, b, c), d4 = Side(a, b, d);
        return ((d1 > 0f && d2 < 0f) || (d1 < 0f && d2 > 0f)) && ((d3 > 0f && d4 < 0f) || (d3 < 0f && d4 > 0f));
    }

    private static void AssertUnique(IEnumerable<string> ids)
    {
        List<string> list = ids.ToList();
        Assert.All(list, id => Assert.False(string.IsNullOrWhiteSpace(id)));
        Assert.Equal(list.Count, list.Distinct().Count());
    }
}

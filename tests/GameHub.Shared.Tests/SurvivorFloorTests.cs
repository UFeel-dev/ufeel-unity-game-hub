using System.Numerics;
using GameHub.Common;
using GameHub.Survivor;

namespace GameHub.Shared.Tests;

public class SurvivorFloorTests
{
    public static TheoryData<SurvivorTerrain> Terrains => new() { SurvivorTerrain.Grove, SurvivorTerrain.Crypt, SurvivorTerrain.Ember, SurvivorTerrain.Rift };

    [Theory]
    [MemberData(nameof(Terrains))]
    public void SameSeedBakesTheSameChunk(SurvivorTerrain terrain)
    {
        UiMeshBatch?[] first = new SurvivorFloorCache(SurvivorFloor.Create(terrain, 77)).Bake(12, 7);
        UiMeshBatch?[] second = new SurvivorFloorCache(SurvivorFloor.Create(terrain, 77)).Bake(12, 7);

        for (int layer = 0; layer < SurvivorFloor.LayerCount; layer++)
        {
            Assert.Equal(first[layer]?.Vertices.ToArray(), second[layer]?.Vertices.ToArray());
            Assert.Equal(first[layer]?.Indices.ToArray(), second[layer]?.Indices.ToArray());
        }
    }

    [Theory]
    [MemberData(nameof(Terrains))]
    public void AChunkDoesNotDependOnTheWayThere(SurvivorTerrain terrain)
    {
        SurvivorFloorCache direct = new(SurvivorFloor.Create(terrain, 77));
        SurvivorFloorCache wandered = new(SurvivorFloor.Create(terrain, 77));
        for (int step = 0; step < 90; step++)
            wandered.Bake(60 - step, (step * 7 % 23) - 40);

        foreach ((int x, int y) in new[] { (-3, 2), (4, -5), (-30, -38), (1900, -2400) })
        {
            UiMeshBatch?[] expected = direct.Bake(x, y);
            UiMeshBatch?[] actual = wandered.Bake(x, y);
            Assert.Contains(expected, batch => batch != null);
            for (int layer = 0; layer < SurvivorFloor.LayerCount; layer++)
                Assert.Equal(expected[layer]?.Vertices.ToArray(), actual[layer]?.Vertices.ToArray());
        }
    }

    [Theory]
    [MemberData(nameof(Terrains))]
    public void ChunksStayWithinOneMesh(SurvivorTerrain terrain)
    {
        SurvivorFloorCache cache = new(SurvivorFloor.Create(terrain, 5));
        int total = 0;
        for (int y = 6; y < 13; y += 2)
        {
            for (int x = 0; x < 20; x += 3)
            {
                foreach (UiMeshBatch? batch in cache.Bake(x, y))
                {
                    int vertices = batch?.Vertices.Length ?? 0;
                    Assert.InRange(vertices, 0, 60000);
                    total += vertices;
                }
            }
        }

        Assert.True(total > 0);
    }

    [Fact]
    public void ReplayedBatchesFollowTransformAndModulate()
    {
        UiMeshBatch batch = UiMeshBatch.Record(new UiRect(0f, 0f, 100f, 100f), canvas => canvas.Rect(new UiRect(0f, 0f, 10f, 10f), new Rgba(1f, 0.5f, 0f)))!;
        UiMeshRecorder replay = new();
        replay.Begin();
        replay.PushTransform(new Vector2(100f, 50f), 0f, Vector2.One);
        replay.PushModulate(new Rgba(1f, 1f, 1f, 0.5f));
        replay.Mesh(batch);
        replay.PopModulate();
        replay.PopTransform();
        replay.End();

        UiMeshBatch result = replay.Result!;
        Assert.Equal(batch.Vertices.Length, result.Vertices.Length);
        Assert.Equal(batch.Vertices[0] + new Vector2(100f, 50f), result.Vertices[0]);
        Assert.Equal(0.5f, result.Shades[0].A, 3);
        Assert.Equal(batch.Shades[0].G * 0.5f, result.Shades[0].G, 3);
    }
}

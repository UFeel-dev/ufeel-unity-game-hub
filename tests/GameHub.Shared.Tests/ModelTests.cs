using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using GameHub.Car;
using GameHub.Common;
using GameHub.Horror;
using Xunit;

namespace GameHub.Shared.Tests;

public sealed class ModelTests
{
    private static IEnumerable<SolidMesh> Meshes => HushFigure.Parts.Select(part => part.Mesh).Concat(CarModel.Body.Concat(CarModel.Wheel).Select(part => part.Mesh));

    [Fact]
    public void EveryMeshIsWellFormed()
    {
        foreach (SolidMesh mesh in Meshes)
        {
            Assert.NotEmpty(mesh.Triangles);
            Assert.Equal(0, mesh.Triangles.Count % 3);
            Assert.InRange(mesh.Vertices.Count, 3, ushort.MaxValue);
            Assert.Equal(mesh.Vertices.Count, mesh.Normals.Count);
            Assert.All(mesh.Triangles, index => Assert.InRange(index, 0, mesh.Vertices.Count - 1));
            Assert.All(mesh.Vertices, vertex => Assert.True(float.IsFinite(vertex.LengthSquared())));
            Assert.All(mesh.Normals, normal => Assert.Equal(1f, normal.Length(), 3));
        }
    }

    [Fact]
    public void SolidsFaceOutwardsAndLiningsInwards()
    {
        SolidMesh ball = new SolidMeshBuilder().Ellipsoid(Vector3.Zero, Vector3.One).Build();
        Assert.All(ball.Vertices.Zip(ball.Normals), pair => Assert.True(Vector3.Dot(pair.First, pair.Second) > 0f));

        SolidMesh rod = new SolidMeshBuilder().Tube(8, (-Vector3.UnitZ, 0.5f), (Vector3.UnitZ, 0.5f)).Build();
        Assert.All(rod.Vertices.Zip(rod.Normals), pair => Assert.True(Vector3.Dot(pair.First, pair.Second) >= -0.001f));

        Vector3[][] rings = { SolidMeshBuilder.Ring(12, turn => new Vector3(MathF.Cos(turn), 0f, MathF.Sin(turn))), SolidMeshBuilder.Ring(12, turn => new Vector3(MathF.Cos(turn), 1f, MathF.Sin(turn))) };
        SolidMesh lining = new SolidMeshBuilder().Loft(rings, inside: true).Build();
        Assert.All(lining.Vertices.Zip(lining.Normals), pair => Assert.True(Vector3.Dot(pair.First, pair.Second) < 0f));
    }

    [Fact]
    public void TheMonsterStaysAboveTheFloor()
    {
        HushFigureAnimator animator = new(new Random(5));
        foreach (MonsterState state in new[] { MonsterState.Roam, MonsterState.Search, MonsterState.Chase })
        {
            for (int frame = 0; frame < 120; frame++)
                animator.Update(1f / 60f, MonsterBrain.RoamSpeed, state, 0f);
            Assert.True(Lowest(animator.Pose) > -0.02f, state.ToString());
        }

        Assert.True(Lowest(HushFigureAnimator.Apparition()) > -0.02f);
    }

    [Fact]
    public void TheMonsterOpensItsMouthWideInAChase()
    {
        HushFigureAnimator animator = new(new Random(5));
        animator.Update(1f, 0f, MonsterState.Roam, 0f);
        float calm = animator.Pose[HushFigure.Jaw].X;
        for (int frame = 0; frame < 120; frame++)
            animator.Update(1f / 60f, MonsterBrain.FastestChase, MonsterState.Chase, 0f);

        Assert.True(animator.Pose[HushFigure.Jaw].X < calm - 0.2f);
        Vector3 teeth = new(0f, 0f, -0.07f);
        Assert.True(Vector3.Transform(teeth, HushFigure.Rotation(animator.Pose[HushFigure.Jaw])).Y < 0f);
    }

    [Fact]
    public void TheCarStandsOnItsWheelsWithinItsHull()
    {
        float ground = -CarModel.HullSize.Y / 2f;
        float tire = CarModel.Wheel.SelectMany(part => part.Mesh.Vertices).Min(vertex => vertex.Y);
        Assert.Equal(4, CarModel.Wheels.Count);
        Assert.All(CarModel.Wheels, wheel => Assert.Equal(ground, wheel.Y + tire, 3));
        Assert.All(CarModel.Wheels.Take(2), wheel => Assert.True(wheel.Z < 0f));

        foreach (Vector3 vertex in CarModel.Body.SelectMany(part => part.Mesh.Vertices))
        {
            Assert.True(vertex.Y > ground);
            Assert.InRange(vertex.X, -0.85f, 0.85f);
            Assert.InRange(vertex.Z, -1.56f, 1.56f);
        }
    }

    [Fact]
    public void TheHoodStaysUnderTheDriversView()
    {
        IEnumerable<Vector3> nose = CarModel.Body.SelectMany(part => part.Mesh.Vertices).Where(vertex => vertex.Z < -1f);
        Assert.All(nose, vertex => Assert.True(vertex.Y < 0.5f));
    }

    private static float Lowest(IReadOnlyList<Vector3> pose)
    {
        return HushFigure.Parts.Min(part => part.Mesh.Vertices.Min(vertex => HushFigure.Point(pose, part.Joint, vertex).Y));
    }
}

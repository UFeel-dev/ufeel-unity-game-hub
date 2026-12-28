using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace GameHub.Survivor
{
    public static class SurvivorSpellPreviews
    {
        private static readonly Vector2 Left = new(-1f, 0f);

        private static readonly Vector2[] Targets =
        {
            new(150f, -70f),
            new(180f, 0f),
            new(150f, 70f),
            new(240f, -35f),
            new(240f, 35f),
            new(300f, 0f),
        };

        private static readonly Vector2[] MeteorImpacts = Join(Ring(Vector2.Zero, 130f, 3, 0f), Ring(Vector2.Zero, 225f, 3, 60f));

        private static readonly Vector2[] ArmageddonImpacts = Join(Ring(Vector2.Zero, 150f, 6, 0f), Ring(Vector2.Zero, 280f, 6, 30f));

        private static readonly Dictionary<string, Func<SurvivorSpellPreviewScene>> Scenes = new()
        {
            [SurvivorSpells.Fireball.Id] = () => AtTargets(5f, Every(0.5f, 1.5f, 4f)),
            [SurvivorSpells.Thrust.Id] = () => AtTargets(5f, Every(0.5f, 2.5f, 4f)),
            [SurvivorSpells.Scythe.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 2.2f,
                Center = new Vector2(40f, 0f),
                Groups = new[] { Group(RightArc(130f)) },
                Casts = new[] { Cast(0.5f) },
            },
            [SurvivorSpells.Cleaver.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 3.4f,
                Center = new Vector2(40f, 0f),
                Groups = new[] { Group(Ring(Vector2.Zero, 125f, 3, -30f, 30f), health: 1.125f, elite: SurvivorEliteModifier.Armored) },
                Casts = new[] { AtPoint(0.4f, new Vector2(200f, 0f)), AtPoint(1.9f, new Vector2(200f, 0f)) },
            },
            [SurvivorSpells.Blizzard.Id] = () => new SurvivorSpellPreviewScene
            {
                Caster = new Vector2(-140f, 0f),
                Zoom = 0.75f,
                Center = new Vector2(40f, 0f),
                Groups = new[] { Group(Hex(new Vector2(200f, 0f), 55f, 1), speed: 0.1f) },
                Casts = new[] { AtEnemies(0.5f) },
            },
            [SurvivorSpells.Whirlwind.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 1.8f,
                Groups = new[] { Group(Ring(Vector2.Zero, 95f, 6, 30f), speed: 0.1f) },
                Casts = new[] { Cast(0.4f) },
            },
            [SurvivorSpells.ToxicCloud.Id] = () => new SurvivorSpellPreviewScene
            {
                Caster = new Vector2(-140f, 0f),
                Zoom = 0.75f,
                Center = new Vector2(40f, 0f),
                Groups = new[] { Group(Hex(new Vector2(190f, 0f), 50f, 1), speed: 0.1f) },
                Casts = new[] { AtEnemies(0.5f) },
            },
            [SurvivorSpells.MeteorShower.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 2.6f,
                Zoom = 0.55f,
                Groups = new[] { Group(Clusters(MeteorImpacts, 26f), speed: 0.1f, health: 1f) },
                Casts = new[] { new SurvivorPreviewCast(0.4f) { Impacts = MeteorImpacts } },
            },
            [SurvivorSpells.Leap.Id] = () => AtTargets(1.7f, new[] { Cast(0.5f) }, 0.6f, Vector2.Zero),
            [SurvivorSpells.Shockwave.Id] = () => Around(2.14f, 0.2f),
            [SurvivorSpells.ArcaneNova.Id] = () => Around(2.36f, 0.6f),
            [SurvivorSpells.BlackHole.Id] = () => new SurvivorSpellPreviewScene
            {
                Caster = new Vector2(-180f, 0f),
                Zoom = 0.75f,
                Center = new Vector2(20f, 0f),
                Groups = new[] { Group(Join(Hex(new Vector2(170f, 0f), 50f, 1), Ring(new Vector2(170f, 0f), 125f, 6, 30f)), speed: 0.1f) },
                Casts = new[] { AtEnemies(0.5f) },
            },
            [SurvivorSpells.Silence.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 3.8f,
                PlayerTakesHits = true,
                Groups = new[] { Group(Ring(Vector2.Zero, 120f, 6, 30f), speed: 0.4f) },
                Casts = new[] { Cast(0.4f) },
            },
            [SurvivorSpells.Confusion.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 4.4f,
                Caster = new Vector2(-60f, 0f),
                Zoom = 0.7f,
                Center = new Vector2(100f, 0f),
                Groups = new[]
                {
                    Group(Ring(new Vector2(-60f, 0f), 110f, 5, 0f), speed: 0.7f),
                    Group(new[] { new Vector2(210f, -50f), new Vector2(220f, 60f), new Vector2(260f, 0f), new Vector2(270f, -120f), new Vector2(270f, 120f) }, speed: 0.3f, health: 1f),
                },
                Casts = new[] { Cast(0.4f) },
            },
            [SurvivorSpells.Decoy.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 3f,
                Caster = new Vector2(40f, 0f),
                Zoom = 0.7f,
                Center = new Vector2(20f, 0f),
                Groups = new[] { Group(Hex(new Vector2(170f, 0f), 45f, 1), speed: 0.6f, health: 1f) },
                Casts = new[] { Cast(0.5f) },
                Moves = new[] { new SurvivorPreviewMove(0.5f, Left * 0.6f), new SurvivorPreviewMove(2f, Vector2.Zero) },
            },
            [SurvivorSpells.SlowTime.Id] = () => Around(5f, 0.2f),
            [SurvivorSpells.Dash.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 2.4f,
                Caster = new Vector2(60f, 0f),
                Zoom = 0.7f,
                Center = new Vector2(-80f, 0f),
                Groups = new[] { Group(Hex(new Vector2(230f, 0f), 40f, 1), speed: 0.9f) },
                Casts = new[] { Cast(0.7f) },
                Moves = new[] { new SurvivorPreviewMove(0f, Left * 0.5f), new SurvivorPreviewMove(1f, Left * 0.25f) },
            },
            [SurvivorSpells.Teleport.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 2.6f,
                Caster = new Vector2(60f, 0f),
                Zoom = 0.7f,
                Center = new Vector2(-80f, 0f),
                Groups = new[] { Group(Ring(new Vector2(60f, 0f), 95f, 7, 0f), speed: 0.5f) },
                Casts = new[] { AtPoint(0.8f, new Vector2(-280f, 0f)) },
            },
            [SurvivorSpells.Grapple.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 2.6f,
                Caster = new Vector2(-230f, 0f),
                Zoom = 0.7f,
                Center = new Vector2(-20f, 0f),
                Groups = new[] { Group(Hex(new Vector2(150f, 0f), 45f, 1), speed: 0.15f) },
                Casts = new[] { Cast(0.5f), Cast(0.95f, SurvivorSpells.ArcaneNova) },
            },
            [SurvivorSpells.ShadowStep.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 2.8f,
                Caster = new Vector2(100f, 0f),
                Zoom = 0.6f,
                Center = new Vector2(-60f, 0f),
                Groups = new[] { Group(Hex(new Vector2(200f, 0f), 40f, 1), speed: 1.2f) },
                Casts = new[] { Cast(0.5f) },
                Moves = new[] { new SurvivorPreviewMove(0f, Left * 0.5f), new SurvivorPreviewMove(0.8f, Left * 0.3f) },
            },
            [SurvivorSpells.Shield.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 3.4f,
                PlayerTakesHits = true,
                Center = new Vector2(20f, 0f),
                Groups = new[] { Group(new[] { new Vector2(70f, 0f) }, speed: 0.5f) },
                Casts = new[] { Cast(0.3f) },
            },
            [SurvivorSpells.Mend.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 3.8f,
                PlayerTakesHits = true,
                Center = new Vector2(20f, 0f),
                Groups = new[] { Group(new[] { new Vector2(70f, 0f) }, speed: 0.5f) },
                Casts = new[] { Cast(2.1f) },
                Moves = new[] { new SurvivorPreviewMove(1.4f, Left * 0.7f), new SurvivorPreviewMove(2f, Vector2.Zero) },
            },
            [SurvivorSpells.Haste.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 3.6f,
                Caster = new Vector2(200f, 0f),
                Zoom = 0.55f,
                Center = new Vector2(-40f, 0f),
                Groups = new[] { Group(Hex(new Vector2(330f, 0f), 40f, 1), speed: 1.2f) },
                Casts = new[] { Cast(0.8f) },
                Moves = new[] { new SurvivorPreviewMove(0f, Left * 0.5f) },
            },
            [SurvivorSpells.Echo.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 2.4f,
                Caster = new Vector2(-90f, 0f),
                Center = new Vector2(70f, 0f),
                Groups = new[] { Group(new[] { new Vector2(150f, -40f), new Vector2(190f, 40f) }, health: 1f) },
                Casts = new[] { Cast(0.5f, SurvivorSpells.Fireball), Cast(1.4f) },
            },
            [SurvivorSpells.Armageddon.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 3f,
                Zoom = 0.45f,
                Groups = new[] { Group(Join(Clusters(ArmageddonImpacts, 32f), Ring(Vector2.Zero, 70f, 6, 30f)), speed: 0.1f) },
                Casts = new[] { new SurvivorPreviewCast(0.4f) { Impacts = ArmageddonImpacts } },
            },
            [SurvivorSpells.AbsoluteZero.Id] = () => Crowd(),
            [SurvivorSpells.PlagueVortex.Id] = () => Crowd(),
            [SurvivorSpells.BladeCyclone.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 3f,
                Zoom = 0.5f,
                Groups = new[]
                {
                    Group(Ring(Vector2.Zero, 85f, 8, 0f), health: 1f),
                    Group(Ring(Vector2.Zero, 300f, 10, 18f), speed: 1.2f, time: 1f),
                },
                Casts = new[] { Cast(0.4f) },
            },
            [SurvivorSpells.PhantomLegion.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 3.6f,
                Caster = new Vector2(100f, 0f),
                Zoom = 0.6f,
                Center = new Vector2(-60f, 0f),
                Groups = new[]
                {
                    Group(Join(Hex(new Vector2(210f, 0f), 40f, 1), Ring(new Vector2(210f, 0f), 85f, 5, 0f)), speed: 1f),
                    Group(new[] { new Vector2(-170f, -190f), new Vector2(-230f, -210f), new Vector2(-170f, 190f), new Vector2(-230f, 210f) }, speed: 0.6f),
                },
                Casts = new[] { Cast(0.5f) },
                Moves = new[] { new SurvivorPreviewMove(0f, Left * 0.5f), new SurvivorPreviewMove(1.4f, Vector2.Zero) },
            },
            [SurvivorSpells.Earthshatter.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 1.7f,
                Caster = new Vector2(-120f, 0f),
                Zoom = 0.5f,
                Groups = new[] { Group(Join(Ring(new Vector2(-120f, 0f), 80f, 6, 30f), Hex(new Vector2(120f, 0f), 50f, 2)), health: 1f) },
                Casts = new[] { Cast(0.4f) },
            },
            [SurvivorSpells.CometLance.Id] = () => AtTargets(1.6f, new[] { Cast(0.5f) }, 0.6f, Vector2.Zero),
            [SurvivorSpells.ReapersHarvest.Id] = () => new SurvivorSpellPreviewScene
            {
                Duration = 1.4f,
                Caster = new Vector2(-140f, 0f),
                Zoom = 0.75f,
                Center = new Vector2(-20f, 0f),
                Groups = new[]
                {
                    Group(new[] { Vector2.Zero }, health: 1f),
                    Group(Join(Hex(new Vector2(120f, 0f), 25f, 1), Hex(new Vector2(-81f, 155f), 25f, 1), Hex(new Vector2(-81f, -155f), 25f, 1)), speed: 0.1f, health: 1f),
                },
                Casts = new[] { Cast(0.5f) },
            },
        };

        public static IReadOnlyCollection<string> Ids => Scenes.Keys;

        public static SurvivorSpellPreviewScene For(SurvivorSpellDefinition spell)
        {
            return Scenes.TryGetValue(spell.Id, out Func<SurvivorSpellPreviewScene>? scene)
                ? scene()
                : AtTargets(5f, Every(0.5f, Math.Max(1.5f, spell.CooldownSeconds), 4f));
        }

        private static SurvivorSpellPreviewScene AtTargets(float duration, SurvivorPreviewCast[] casts, float zoom = 0.9f, Vector2? center = null)
        {
            return new SurvivorSpellPreviewScene
            {
                Duration = duration,
                Caster = new Vector2(-90f, 0f),
                Zoom = zoom,
                Center = center ?? new Vector2(70f, 0f),
                Groups = new[] { Group(Targets) },
                Casts = casts,
            };
        }

        private static SurvivorSpellPreviewScene Around(float duration, float speed)
        {
            return new SurvivorSpellPreviewScene
            {
                Duration = duration,
                Groups = new[] { Group(Ring(Vector2.Zero, 130f, 6, 0f), speed: speed) },
                Casts = new[] { Cast(0.5f) },
            };
        }

        private static SurvivorSpellPreviewScene Crowd()
        {
            return new SurvivorSpellPreviewScene
            {
                Duration = 3.6f,
                Caster = new Vector2(-200f, 0f),
                Zoom = 0.5f,
                Groups = new[] { Group(Hex(new Vector2(180f, 0f), 55f, 3), speed: 0.1f) },
                Casts = new[] { AtEnemies(0.5f) },
            };
        }

        private static SurvivorPreviewGroup Group(Vector2[] positions, float speed = 0.2f, float health = 2f, float time = 0f, SurvivorEliteModifier? elite = null)
        {
            return new SurvivorPreviewGroup { Positions = positions, Speed = speed, Health = health, Time = time, Elite = elite };
        }

        private static SurvivorPreviewCast Cast(float time, SurvivorSpellDefinition? spell = null) => new(time, spell);

        private static SurvivorPreviewCast AtEnemies(float time) => new(time) { Aim = SurvivorPreviewAim.Enemies };

        private static SurvivorPreviewCast AtPoint(float time, Vector2 point) => new(time) { Aim = SurvivorPreviewAim.Point, Point = point };

        private static SurvivorPreviewCast[] Every(float first, float interval, float until)
        {
            List<SurvivorPreviewCast> casts = new();
            for (float time = first; time < until; time += interval)
                casts.Add(Cast(time));

            return casts.ToArray();
        }

        private static Vector2[] RightArc(float radius) => Ring(Vector2.Zero, radius, 6, 0f).Where(position => position.X > 0f).ToArray();

        private static Vector2[] Ring(Vector2 center, float radius, int count, float fromDegrees, float toDegrees)
        {
            Vector2[] positions = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                float degrees = fromDegrees + ((toDegrees - fromDegrees) * i / Math.Max(1, count - 1));
                positions[i] = center + (SurvivorMath.FromAngle(degrees * MathF.PI / 180f) * radius);
            }

            return positions;
        }

        private static Vector2[] Ring(Vector2 center, float radius, int count, float phaseDegrees)
        {
            Vector2[] positions = new Vector2[count];
            for (int i = 0; i < count; i++)
                positions[i] = center + (SurvivorMath.FromAngle((phaseDegrees * MathF.PI / 180f) + (SurvivorMath.Tau * i / count)) * radius);

            return positions;
        }

        private static Vector2[] Hex(Vector2 center, float spacing, int rings)
        {
            List<Vector2> positions = new() { center };
            for (int ring = 1; ring <= rings; ring++)
                positions.AddRange(Ring(center, spacing * ring, 6 * ring, ring % 2 == 0 ? 30f : 0f));

            return positions.ToArray();
        }

        private static Vector2[] Clusters(Vector2[] centers, float spacing) => centers.SelectMany(center => Hex(center, spacing, 1)).ToArray();

        private static Vector2[] Join(params Vector2[][] parts) => parts.SelectMany(part => part).ToArray();
    }
}

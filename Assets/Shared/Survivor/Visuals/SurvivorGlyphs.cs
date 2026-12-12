using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public static class SurvivorGlyphs
    {
        private const float Tau = MathF.PI * 2f;

        private static readonly Dictionary<string, Glyph> Glyphs = new()
        {
            ["arcane_nova"] = ArcaneNova(),
            ["black_hole"] = BlackHole(),
            ["blizzard"] = Snowflake(0.86f),
            ["cleaver"] = Cleaver(),
            ["confusion"] = Confusion(),
            ["dash"] = Dash(),
            ["decoy"] = Decoy(),
            ["echo"] = Echo(),
            ["fireball"] = Fireball(new Vector2(0.26f, -0.26f), 0.3f, 0.5f, 0.8f),
            ["meteor_shower"] = MeteorShower(),
            ["whirlwind"] = Triskele(0.86f),
            ["thrust"] = Thrust(),
            ["leap"] = Leap(),
            ["shockwave"] = Shockwave(),
            ["shadow_step"] = ShadowStep(),
            ["toxic_cloud"] = ToxicCloud(),
            ["grapple"] = Grapple(),
            ["scythe"] = Scythe(),
            ["haste"] = Bolt(),
            ["shield"] = Shield(),
            ["mend"] = Mend(),
            ["silence"] = Silence(),
            ["slow_time"] = SlowTime(),
            ["teleport"] = Teleport(),
            ["armageddon"] = Armageddon(),
            ["absolute_zero"] = AbsoluteZero(),
            ["plague_vortex"] = PlagueVortex(),
            ["blade_cyclone"] = BladeCyclone(),
            ["phantom_legion"] = PhantomLegion(),
            ["earthshatter"] = Earthshatter(),
            ["comet_lance"] = CometLance(),
            ["reapers_harvest"] = ReapersHarvest(),
            ["arcane_force"] = Sword(),
            ["bounty"] = Star(),
            ["fleet_foot"] = Chevron(Chevron(new Glyph(), -0.2f, 0.56f), 0.4f, 0.56f),
            ["lucky_strike"] = Die(),
            ["magnetism"] = Magnet(),
            ["orb_pull"] = OrbPull(),
            ["piercing"] = Piercing(),
            ["quick_thinking"] = QuickThinking(),
            ["second_wind"] = Heart(new Vector2(-0.3f, -0.24f), 0.6f).Add(Heart(new Vector2(0.3f, 0.3f), 0.6f)),
            ["spell_area"] = Area(),
            ["swift_projectiles"] = SwiftProjectiles(),
            ["vitality"] = Heart(new Vector2(-0.1f, 0.06f), 0.86f).Line(new(0.62f, -0.86f), new(0.62f, -0.38f)).Line(new(0.38f, -0.62f), new(0.86f, -0.62f)),
        };

        public static bool Has(string id) => Glyphs.ContainsKey(id);

        public static Rgba Color(string id)
        {
            foreach (SurvivorSpellDefinition spell in SurvivorSpells.All)
            {
                if (spell.Id == id)
                    return spell.IconColor;
            }

            foreach (SurvivorEvolutionDefinition evolution in SurvivorEvolutions.All)
            {
                if (evolution.Evolved?.Id == id)
                    return evolution.Evolved.IconColor;
            }

            return UiPalette.Text;
        }

        public static void Draw(SurvivorMeshCanvas canvas, string id, Vector2 center, float radius, Rgba color, float width)
        {
            if (!Glyphs.TryGetValue(id, out Glyph? glyph))
                return;

            Span<Vector2> scaled = stackalloc Vector2[64];
            foreach (Part part in glyph.Parts)
            {
                Vector2 at = center + (part.Center * radius);
                switch (part.Kind)
                {
                    case PartKind.Ring:
                        canvas.Arc(at, part.Radius * radius, 0f, Tau, 40, color, width, true);
                        break;
                    case PartKind.Dot:
                        canvas.Circle(at, MathF.Max(part.Radius * radius, width * 0.75f), color);
                        break;
                    default:
                        int count = Math.Min(part.Points.Length, scaled.Length);
                        for (int i = 0; i < count; i++)
                            scaled[i] = center + (part.Points[i] * radius);
                        canvas.Polyline(scaled[..count], color, width, true);
                        canvas.Circle(scaled[0], width / 2f, color);
                        canvas.Circle(scaled[count - 1], width / 2f, color);
                        break;
                }
            }
        }

        private static Vector2 Polar(float degrees, float radius) => Polar(degrees, radius, Vector2.Zero);

        private static Vector2 Polar(float degrees, float radius, Vector2 center)
        {
            float angle = degrees * MathF.PI / 180f;
            return center + (radius * new Vector2(MathF.Cos(angle), MathF.Sin(angle)));
        }

        private static Glyph Sword()
        {
            return new Glyph()
                .Closed(new(0f, -0.88f), new(0.13f, -0.66f), new(0.13f, 0.3f), new(-0.13f, 0.3f), new(-0.13f, -0.66f))
                .Line(new(-0.42f, 0.3f), new(0.42f, 0.3f))
                .Line(new(0f, 0.3f), new(0f, 0.66f))
                .Dot(new(0f, 0.8f), 0.1f);
        }

        private static Glyph Star()
        {
            Vector2[] points = new Vector2[10];
            for (int k = 0; k < points.Length; k++)
                points[k] = Polar(-90f + (k * 36f), k % 2 == 0 ? 0.84f : 0.36f);
            return new Glyph().Closed(points);
        }

        private static Glyph Die()
        {
            return new Glyph()
                .Closed(new(-0.62f, -0.62f), new(0.62f, -0.62f), new(0.62f, 0.62f), new(-0.62f, 0.62f))
                .Dot(new(-0.3f, -0.3f), 0.11f)
                .Dot(new(0.3f, 0.3f), 0.11f);
        }

        private static Glyph Magnet()
        {
            return new Glyph()
                .Arc(new(0f, 0.06f), 0.56f, 0f, 180f)
                .Line(new(0.56f, 0.06f), new(0.56f, -0.74f))
                .Line(new(-0.56f, 0.06f), new(-0.56f, -0.74f))
                .Line(new(0.36f, -0.5f), new(0.76f, -0.5f))
                .Line(new(-0.36f, -0.5f), new(-0.76f, -0.5f));
        }

        private static Glyph OrbPull()
        {
            Glyph glyph = new Glyph().Dot(Vector2.Zero, 0.2f);
            foreach (float a in new[] { -90f, 30f, 150f })
                glyph.Line(Polar(a, 0.9f), Polar(a, 0.42f)).Head(Polar(a, 0.42f), a + 180f, 0.2f);
            return glyph;
        }

        private static Glyph Piercing()
        {
            return new Glyph()
                .Ring(new(-0.36f, 0f), 0.22f)
                .Ring(new(0.24f, 0f), 0.22f)
                .Line(new(-0.94f, 0f), new(0.86f, 0f))
                .Head(new(0.88f, 0f), 0f);
        }

        private static Glyph QuickThinking()
        {
            Vector2 center = new(0f, 0.06f);
            return new Glyph()
                .Arc(center, 0.72f, -50f, 240f)
                .Head(Polar(240f, 0.72f, center), 330f, 0.26f)
                .Line(center, new(0f, -0.34f))
                .Line(center, new(0.28f, 0.24f));
        }

        private static Glyph Heart(Vector2 offset, float scale)
        {
            Vector2 left = new(-0.36f, -0.22f);
            Vector2 right = new(0.36f, -0.22f);
            return new Glyph()
                .Arc(left, 0.38f, 135f, 360f)
                .Arc(right, 0.38f, 180f, 405f)
                .Line(Polar(135f, 0.38f, left), new(0f, 0.72f), Polar(405f, 0.38f, right))
                .Moved(offset, scale);
        }

        private static Glyph Mend()
        {
            return Heart(new Vector2(0f, -0.02f), 0.96f)
                .Line(new(0f, -0.24f), new(-0.12f, 0f), new(0.1f, 0.22f), new(0f, 0.44f))
                .Line(new(-0.22f, -0.1f), new(0.12f, -0.1f))
                .Line(new(-0.16f, 0.11f), new(0.2f, 0.11f))
                .Line(new(-0.14f, 0.33f), new(0.18f, 0.33f));
        }

        private static Glyph Area()
        {
            Glyph glyph = new Glyph().Ring(Vector2.Zero, 0.3f);
            foreach (float a in new[] { -135f, -45f, 45f, 135f })
            {
                Vector2 corner = Polar(a, 0.84f);
                glyph.Line(Polar(a + 135f, 0.38f, corner), corner, Polar(a + 225f, 0.38f, corner));
            }

            return glyph;
        }

        private static Glyph SwiftProjectiles()
        {
            return new Glyph()
                .Line(new(-0.4f, 0f), new(0.74f, 0f))
                .Head(new(0.82f, 0f), 0f, 0.3f)
                .Line(new(-0.86f, -0.34f), new(-0.1f, -0.34f))
                .Line(new(-0.86f, 0.34f), new(-0.1f, 0.34f));
        }

        private static Glyph ArcaneNova()
        {
            Glyph glyph = new Glyph().Dot(Vector2.Zero, 0.17f);
            for (int a = -90; a < 270; a += 60)
                glyph.Line(Polar(a, 0.44f), Polar(a, 0.86f));
            return glyph;
        }

        private static Glyph BlackHole() => new Glyph().Spiral(1.5f, 0.86f, 0.12f, Vector2.Zero, 1f).Dot(Vector2.Zero, 0.12f);

        private static Glyph Snowflake(float radius)
        {
            Glyph glyph = new();
            for (int a = -90; a < 270; a += 60)
            {
                glyph.Line(Vector2.Zero, Polar(a, radius));
                Vector2 middle = Polar(a, radius * 0.5f);
                glyph.Line(Polar(a - 38, radius * 0.34f, middle), middle, Polar(a + 38, radius * 0.34f, middle));
            }

            return glyph;
        }

        private static Glyph Cleaver()
        {
            return new Glyph()
                .Closed(new(-0.74f, -0.46f), new(0.1f, -0.46f), new(0.1f, 0.5f), new(-0.74f, 0.5f))
                .Line(new(0.1f, -0.4f), new(0.86f, -0.4f), new(0.86f, -0.2f), new(0.1f, -0.2f))
                .Dot(new(-0.5f, -0.24f), 0.08f)
                .Rotated(-24f);
        }

        private static Glyph Confusion()
        {
            return new Glyph()
                .Line(new(-0.74f, -0.3f), new(0.7f, -0.3f)).Head(new(0.74f, -0.3f), 0f)
                .Line(new(0.74f, 0.3f), new(-0.7f, 0.3f)).Head(new(-0.74f, 0.3f), 180f);
        }

        private static Glyph Chevron(Glyph glyph, float x, float size)
        {
            return glyph.Line(new(x - (size * 0.55f), -size), new(x + (size * 0.45f), 0f), new(x - (size * 0.55f), size));
        }

        private static Glyph Dash()
        {
            return Chevron(new Glyph(), 0.42f, 0.56f)
                .Line(new(-0.86f, -0.3f), new(-0.22f, -0.3f))
                .Line(new(-0.96f, 0f), new(0f, 0f))
                .Line(new(-0.86f, 0.3f), new(-0.22f, 0.3f));
        }

        private static Glyph Figure(Glyph glyph, Vector2 offset, float scale)
        {
            Glyph figure = new Glyph()
                .Ring(new(0f, -0.42f), 0.2f)
                .Closed(new(0f, -0.2f), new(0.42f, 0.62f), new(-0.42f, 0.62f));
            return glyph.Add(figure.Moved(offset, scale));
        }

        private static Glyph Decoy()
        {
            Glyph glyph = Figure(new Glyph(), new(0f, 0.06f), 1f);
            Vector2 head = new(0f, -0.36f);
            foreach (float a in new[] { -150f, -30f })
                glyph.Line(Polar(a, 0.36f, head), Polar(a, 0.54f, head));
            return glyph.Line(new(-0.62f, 0f), new(-0.84f, -0.1f)).Line(new(0.62f, 0f), new(0.84f, -0.1f));
        }

        private static Glyph Echo()
        {
            Vector2 origin = new(-0.52f, 0f);
            return new Glyph().Dot(origin, 0.13f).Arc(origin, 0.5f, -48f, 48f).Arc(origin, 0.9f, -40f, 40f).Arc(origin, 1.3f, -26f, 26f);
        }

        private static Glyph Fireball(Vector2 center, float radius, float shortTrail, float longTrail)
        {
            Vector2 back = new(-0.707f, 0.707f);
            Vector2 side = new(0.707f, 0.707f);
            Glyph glyph = new Glyph().Ring(center, radius);
            for (int k = -1; k <= 1; k++)
            {
                Vector2 start = center + (side * k * radius * 0.62f) + (back * (radius + 0.08f));
                glyph.Line(start, start + (back * (k == 0 ? longTrail : shortTrail)));
            }

            return glyph;
        }

        private static Glyph Meteor(Glyph glyph, Vector2 center, float trail)
        {
            return glyph.Dot(center, 0.13f).Line(Polar(-120f, 0.2f, center), Polar(-120f, 0.2f + trail, center));
        }

        private static Glyph MeteorShower()
        {
            Glyph glyph = new();
            Meteor(glyph, new(-0.42f, 0.42f), 0.46f);
            Meteor(glyph, new(0.18f, 0.62f), 0.46f);
            return Meteor(glyph, new(0.56f, 0.05f), 0.46f);
        }

        private static Glyph Triskele(float radius)
        {
            Glyph glyph = new();
            for (int k = 0; k < 3; k++)
            {
                Vector2[] arm = new Vector2[15];
                for (int t = 0; t < arm.Length; t++)
                    arm[t] = Polar(-90f + (k * 120f) + (150f * t / 14f), 0.14f + ((radius - 0.14f) * t / 14f));
                glyph.Line(arm);
            }

            return glyph.Dot(Vector2.Zero, 0.1f);
        }

        private static Glyph Spear(Glyph glyph, Vector2 tip, Vector2 tail)
        {
            float angle = MathF.Atan2(tip.Y - tail.Y, tip.X - tail.X) * 180f / MathF.PI;
            Vector2 neck = Polar(angle + 180f, 0.34f, tip);
            return glyph.Line(tail, neck).Closed(neck, Polar(angle + 90f, 0.14f, neck), tip, Polar(angle - 90f, 0.14f, neck));
        }

        private static Glyph Thrust()
        {
            return Spear(new Glyph(), new(0.78f, -0.52f), new(-0.78f, 0.52f))
                .Line(new(0.48f, -0.02f), new(0.68f, 0.18f), new(0.5f, 0.3f), new(0.76f, 0.56f));
        }

        private static Glyph Leap()
        {
            Vector2 landing = new(0.6f, 0.66f);
            return new Glyph()
                .Curve(new(-0.82f, 0.5f), new(-0.1f, -1.1f), new(0.52f, 0.42f))
                .Head(new(0.52f, 0.42f), 58f, 0.22f)
                .Line(Polar(-160f, 0.18f, landing), Polar(-160f, 0.34f, landing))
                .Line(Polar(-20f, 0.18f, landing), Polar(-20f, 0.34f, landing))
                .Line(new(0.2f, 0.7f), new(0.98f, 0.7f));
        }

        private static Glyph Shockwave() => new Glyph().Dot(Vector2.Zero, 0.14f).Ring(Vector2.Zero, 0.46f).Ring(Vector2.Zero, 0.82f);

        private static Glyph ShadowStep()
        {
            Glyph glyph = Chevron(new Glyph(), 0.46f, 0.56f);
            return Chevron(glyph, 0.04f, 0.42f).Line(new(-0.96f, 0f), new(-0.8f, 0f)).Line(new(-0.66f, 0f), new(-0.5f, 0f));
        }

        private static Glyph ToxicCloud()
        {
            return new Glyph().Ring(new(-0.3f, 0.22f), 0.32f).Ring(new(0.32f, 0.36f), 0.22f).Ring(new(0.2f, -0.32f), 0.24f).Dot(new(-0.46f, -0.5f), 0.09f);
        }

        private static Glyph Grapple()
        {
            return new Glyph()
                .Ring(new(0.22f, -0.72f), 0.13f)
                .Line(new(0.22f, -0.59f), new(0.22f, 0.24f))
                .Arc(new(-0.06f, 0.24f), 0.28f, 0f, 180f)
                .Line(new(-0.34f, 0.24f), new(-0.2f, 0f));
        }

        private static Glyph Scythe()
        {
            Vector2 top = new(0.12f, -0.78f);
            Vector2 tip = new(-0.94f, -0.12f);
            Vector2[] outer = Quad(top, new(-0.56f, -1.04f), tip, 14);
            Vector2[] inner = Quad(tip, new(-0.46f, -0.6f), new(0.1f, -0.5f), 14);
            Vector2[] blade = new Vector2[outer.Length + inner.Length - 1];
            outer.CopyTo(blade, 0);
            Array.Copy(inner, 1, blade, outer.Length, inner.Length - 1);
            return new Glyph().Line(top, new(0.44f, 0.88f)).Line(new(0.18f, 0.3f), new(0.46f, 0.2f)).Line(blade);
        }

        private static Glyph Bolt()
        {
            return new Glyph().Closed(new(0.18f, -0.86f), new(-0.32f, 0.08f), new(0.06f, 0.08f), new(-0.14f, 0.86f), new(0.4f, -0.16f), new(0.02f, -0.16f));
        }

        private static Glyph Shield()
        {
            return new Glyph()
                .Closed(new(-0.6f, -0.66f), new(0.6f, -0.66f), new(0.6f, 0.04f), new(0f, 0.82f), new(-0.6f, 0.04f))
                .Line(new(-0.6f, -0.22f), new(0.6f, -0.22f));
        }

        private static Glyph Silence()
        {
            return new Glyph()
                .Ring(Vector2.Zero, 0.8f)
                .Line(new(0f, -0.5f), new(0f, 0.34f))
                .Line(new(-0.22f, 0.18f), new(0.22f, 0.18f))
                .Line(new(-0.56f, 0.56f), new(0.56f, -0.56f));
        }

        private static Glyph SlowTime()
        {
            return new Glyph()
                .Line(new(-0.46f, -0.78f), new(0.46f, -0.78f))
                .Line(new(-0.46f, 0.78f), new(0.46f, 0.78f))
                .Line(new(-0.36f, -0.78f), new(0.36f, 0.78f))
                .Line(new(0.36f, -0.78f), new(-0.36f, 0.78f))
                .Dot(new(0f, 0.56f), 0.1f);
        }

        private static Glyph Teleport()
        {
            Vector2 from = new(-0.52f, 0.46f);
            Vector2 to = new(0.5f, -0.42f);
            Glyph glyph = new Glyph().Ring(from, 0.18f).Ring(to, 0.18f);
            foreach (float t in new[] { 0.33f, 0.5f, 0.67f })
                glyph.Dot(Vector2.Lerp(from, to, t), 0.06f);
            foreach (float a in new[] { -90f, 0f, -45f, 45f, 180f })
                glyph.Line(Polar(a, 0.28f, to), Polar(a, 0.44f, to));
            return glyph;
        }

        private static Glyph Armageddon()
        {
            Glyph glyph = Fireball(new(0.3f, -0.3f), 0.28f, 0.45f, 0.7f);
            Meteor(glyph, new(-0.52f, -0.3f), 0.32f);
            return Meteor(glyph, new(0.48f, 0.52f), 0.32f);
        }

        private static Glyph AbsoluteZero()
        {
            Vector2[] hexagon = new Vector2[6];
            for (int k = 0; k < 6; k++)
                hexagon[k] = Polar(-90f + (60f * k), 0.96f);
            return Snowflake(0.7f).Closed(hexagon);
        }

        private static Glyph PlagueVortex()
        {
            return new Glyph()
                .Spiral(1.25f, 0.52f, 0.1f, Vector2.Zero, 1f)
                .Dot(Vector2.Zero, 0.1f)
                .Ring(new(-0.62f, 0.42f), 0.2f)
                .Ring(new(0.64f, 0.36f), 0.16f)
                .Ring(new(0.16f, -0.74f), 0.17f);
        }

        private static Glyph BladeCyclone()
        {
            Glyph glyph = Triskele(0.6f);
            for (int k = 0; k < 6; k++)
            {
                float a = -90f + (60f * k);
                Vector2 edge = Polar(a, 0.86f);
                glyph.Line(Polar(a - 90f, 0.16f, edge), Polar(a + 90f, 0.16f, edge));
            }

            return glyph;
        }

        private static Glyph PhantomLegion()
        {
            Glyph glyph = Figure(new Glyph(), new(-0.5f, 0.3f), 0.58f);
            Figure(glyph, new(0.5f, 0.3f), 0.58f);
            return Figure(glyph, new(0f, -0.38f), 0.58f);
        }

        private static Glyph Earthshatter()
        {
            Vector2 landing = new(0.2f, 0.68f);
            return new Glyph()
                .Curve(new(-0.86f, 0.3f), new(-0.5f, -0.8f), new(0f, 0.5f))
                .Arc(landing, 0.24f, 180f, 360f)
                .Arc(landing, 0.46f, 190f, 350f)
                .Arc(landing, 0.68f, 200f, 340f)
                .Line(new(-0.9f, 0.68f), new(0.96f, 0.68f));
        }

        private static Glyph CometLance()
        {
            return Spear(new Glyph(), new(0.86f, 0f), new(-0.3f, 0f))
                .Line(new(-0.92f, -0.3f), new(-0.46f, -0.3f))
                .Line(new(-0.98f, 0f), new(-0.42f, 0f))
                .Line(new(-0.92f, 0.3f), new(-0.46f, 0.3f))
                .Line(new(0.36f, 0.22f), new(0.54f, 0.42f), new(0.38f, 0.54f), new(0.6f, 0.78f));
        }

        private static Glyph ReapersHarvest()
        {
            Glyph glyph = new Glyph().Add(Scythe().Moved(new(0.08f, 0.06f), 0.78f));
            foreach (float a in new[] { -90f, 0f, 90f, 180f })
                glyph.Arc(Vector2.Zero, 0.96f, a + 10f, a + 70f);
            return glyph;
        }

        private static Vector2[] Quad(Vector2 from, Vector2 control, Vector2 to, int steps)
        {
            Vector2[] points = new Vector2[steps + 1];
            for (int k = 0; k <= steps; k++)
            {
                float t = (float)k / steps;
                points[k] = ((1f - t) * (1f - t) * from) + (2f * (1f - t) * t * control) + (t * t * to);
            }

            return points;
        }

        private enum PartKind
        {
            Line,
            Ring,
            Dot,
        }

        private sealed class Part
        {
            public Part(PartKind kind, Vector2[] points, Vector2 center, float radius)
            {
                Kind = kind;
                Points = points;
                Center = center;
                Radius = radius;
            }

            public PartKind Kind { get; }

            public Vector2[] Points { get; }

            public Vector2 Center { get; }

            public float Radius { get; }

            public Part Transformed(Func<Vector2, Vector2> transform, float scale)
            {
                Vector2[] points = new Vector2[Points.Length];
                for (int i = 0; i < points.Length; i++)
                    points[i] = transform(Points[i]);
                return new Part(Kind, points, transform(Center), Radius * scale);
            }
        }

        private sealed class Glyph
        {
            public List<Part> Parts { get; } = new();

            public Glyph Line(params Vector2[] points)
            {
                Parts.Add(new Part(PartKind.Line, points, Vector2.Zero, 0f));
                return this;
            }

            public Glyph Closed(params Vector2[] points)
            {
                Vector2[] loop = new Vector2[points.Length + 1];
                points.CopyTo(loop, 0);
                loop[^1] = points[0];
                return Line(loop);
            }

            public Glyph Ring(Vector2 center, float radius)
            {
                Parts.Add(new Part(PartKind.Ring, Array.Empty<Vector2>(), center, radius));
                return this;
            }

            public Glyph Dot(Vector2 center, float radius)
            {
                Parts.Add(new Part(PartKind.Dot, Array.Empty<Vector2>(), center, radius));
                return this;
            }

            public Glyph Arc(Vector2 center, float radius, float from, float to)
            {
                Vector2[] points = new Vector2[17];
                for (int k = 0; k < points.Length; k++)
                    points[k] = Polar(from + ((to - from) * k / 16f), radius, center);
                return Line(points);
            }

            public Glyph Spiral(float turns, float outer, float inner, Vector2 center, float scale)
            {
                Vector2[] points = new Vector2[41];
                for (int k = 0; k < points.Length; k++)
                    points[k] = Polar(-90f + (360f * turns * k / 40f), (outer + ((inner - outer) * k / 40f)) * scale, center);
                return Line(points);
            }

            public Glyph Curve(Vector2 from, Vector2 control, Vector2 to) => Line(Quad(from, control, to, 14));

            public Glyph Head(Vector2 tip, float angle, float size = 0.24f)
            {
                return Line(Polar(angle + 180f - 32f, size, tip), tip, Polar(angle + 180f + 32f, size, tip));
            }

            public Glyph Add(Glyph other)
            {
                Parts.AddRange(other.Parts);
                return this;
            }

            public Glyph Moved(Vector2 offset, float scale)
            {
                Glyph moved = new();
                foreach (Part part in Parts)
                    moved.Parts.Add(part.Transformed(point => (point * scale) + offset, scale));
                return moved;
            }

            public Glyph Rotated(float degrees)
            {
                float angle = degrees * MathF.PI / 180f;
                float cos = MathF.Cos(angle);
                float sin = MathF.Sin(angle);
                Glyph rotated = new();
                foreach (Part part in Parts)
                    rotated.Parts.Add(part.Transformed(point => new Vector2((point.X * cos) - (point.Y * sin), (point.X * sin) + (point.Y * cos)), 1f));
                return rotated;
            }
        }
    }
}

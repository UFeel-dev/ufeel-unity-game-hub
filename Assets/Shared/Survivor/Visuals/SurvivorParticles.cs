using GameHub.Common;
using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorParticles
    {
        private Particle[] particles = new Particle[1024];

        public int Count { get; private set; }

        public int Budget { get; set; } = 6000;

        public void Clear() => Count = 0;

        public void Emit(SurvivorEmitter settings, Matrix3x2 transform, SurvivorRandom random)
        {
            if (Count >= Budget)
                return;

            if (Count == particles.Length)
                Array.Resize(ref particles, particles.Length * 2);

            Vector2 origin = transform.Translation;
            Vector2 offset = settings.EmissionShape switch
            {
                SurvivorEmissionShape.Disk => SurvivorMath.FromAngle(random.Angle()) * settings.EmissionRadius * MathF.Sqrt(random.Value()),
                SurvivorEmissionShape.Ring => SurvivorMath.FromAngle(random.Angle()) * settings.EmissionRadius,
                _ => Vector2.Zero,
            };
            float angle = settings.Direction.Angle() + SurvivorMath.DegToRad(((random.Value() * 2f) - 1f) * settings.SpreadDegrees);
            Vector2 velocity = SurvivorMath.FromAngle(angle) * SurvivorMath.Lerp(settings.VelocityMin, settings.VelocityMax, random.Value());
            particles[Count++] = new Particle
            {
                Settings = settings,
                Origin = origin,
                Position = Vector2.Transform(offset, transform),
                Velocity = Vector2.TransformNormal(velocity, transform),
                Scale = SurvivorMath.Lerp(settings.ScaleMin, settings.ScaleMax, random.Value()),
                Damping = SurvivorMath.Lerp(settings.DampingMin, settings.DampingMax, random.Value()),
                Radial = SurvivorMath.Lerp(settings.RadialAccelMin, settings.RadialAccelMax, random.Value()),
                Tangential = SurvivorMath.Lerp(settings.TangentialAccelMin, settings.TangentialAccelMax, random.Value()),
            };
        }

        public void Tick(float deltaTime)
        {
            int write = 0;
            for (int read = 0; read < Count; read++)
            {
                Particle particle = particles[read];
                particle.Age += deltaTime;
                if (particle.Age >= particle.Settings.Lifetime)
                    continue;

                Vector2 fromOrigin = particle.Position - particle.Origin;
                Vector2 force = particle.Settings.Gravity;
                if (particle.Radial != 0f || particle.Tangential != 0f)
                {
                    Vector2 outward = fromOrigin.Normalized();
                    force += (outward * particle.Radial) + (new Vector2(-outward.Y, outward.X) * particle.Tangential);
                }

                particle.Velocity += force * deltaTime;
                if (particle.Damping > 0f)
                {
                    float speed = particle.Velocity.Length();
                    float damped = speed - (particle.Damping * deltaTime);
                    particle.Velocity = damped <= 0f ? Vector2.Zero : particle.Velocity / speed * damped;
                }

                particle.Position += particle.Velocity * deltaTime;
                particles[write++] = particle;
            }

            Count = write;
        }

        public void Draw(IUiCanvas canvas)
        {
            for (int i = 0; i < Count; i++)
            {
                ref Particle particle = ref particles[i];
                SurvivorEmitter settings = particle.Settings;
                canvas.Glow(particle.Position, SurvivorGlowShape.TextureRadius * particle.Scale, settings.ColorAt(particle.Age / settings.Lifetime), settings.Additive);
            }
        }

        private struct Particle
        {
            public SurvivorEmitter Settings;
            public Vector2 Origin;
            public Vector2 Position;
            public Vector2 Velocity;
            public float Age;
            public float Scale;
            public float Damping;
            public float Radial;
            public float Tangential;
        }
    }
}

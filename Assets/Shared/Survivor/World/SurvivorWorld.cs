using GameHub.Common;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorWorld
    {
        private const int ParticleLayer = 0;

        private readonly List<SurvivorEntity> entities = new();
        private readonly List<SurvivorEntity> removed = new();
        private readonly List<SurvivorEntity> drawOrder = new();
        private readonly List<(float Due, Action Action)> timers = new();
        private readonly List<Action> deferred = new();
        private readonly List<Action> running = new();
        private int nextOrder;
        private bool ticking;

        public SurvivorWorld(ISurvivorAudio? audio = null, ISurvivorInput? input = null, int? seed = null)
        {
            Random = new SurvivorRandom(seed);
            EffectsRandom = new SurvivorRandom(seed);
            Input = input ?? NoSurvivorInput.Instance;
            Sounds = new SurvivorSounds(this, audio ?? SilentSurvivorAudio.Instance, SurvivorCues.All);
            Enemies = new SurvivorEnemyRegistry();
            Telegraphs = new SurvivorTelegraphField();
            Hazards = new SurvivorHazardField();
            EnemyProjectiles = new SurvivorEnemyProjectileField();
            Texts = new SurvivorFloatingText();
            Orbs = new SurvivorOrbField();
            Bursts = new SurvivorBurst();
            Add(Enemies);
            Add(Orbs);
            Add(Hazards);
            Add(Telegraphs);
            Add(EnemyProjectiles);
            Add(Bursts);
            Add(Texts);
        }

        public SurvivorRandom Random { get; }

        public SurvivorRandom EffectsRandom { get; }

        public ISurvivorInput Input { get; }

        public Vector2 CameraOffset { get; set; }

        public SurvivorSounds Sounds { get; }

        public SurvivorParticles Particles { get; } = new();

        public SurvivorEnemyRegistry Enemies { get; }

        public SurvivorTelegraphField Telegraphs { get; }

        public SurvivorHazardField Hazards { get; }

        public SurvivorEnemyProjectileField EnemyProjectiles { get; }

        public SurvivorFloatingText Texts { get; }

        public SurvivorOrbField Orbs { get; }

        public SurvivorBurst Bursts { get; }

        public SurvivorGameManager Game { get; set; } = null!;

        public SurvivorPlayerController Player { get; set; } = null!;

        public float Time { get; private set; }

        public float UnscaledTime { get; private set; }

        public float DeltaTime { get; private set; }

        public float UnscaledDeltaTime { get; private set; }

        public ulong Frame { get; private set; }

        public IReadOnlyList<SurvivorEntity> Entities => entities;

        public int EffectCount => entities.Count;

        public T Add<T>(T entity)
            where T : SurvivorEntity
        {
            entity.Order = nextOrder++;
            entities.Add(entity);
            entity.Attach(this);
            return entity;
        }

        public void After(float seconds, Action action) => timers.Add((Time + seconds, action));

        public void Defer(Action action) => deferred.Add(action);

        public void Tick(float deltaTime, float unscaledDeltaTime)
        {
            Frame++;
            DeltaTime = deltaTime;
            UnscaledDeltaTime = unscaledDeltaTime;
            Time += deltaTime;
            UnscaledTime += unscaledDeltaTime;
            ticking = true;
            try
            {
                int count = entities.Count;
                for (int i = 0; i < count; i++)
                {
                    SurvivorEntity entity = entities[i];
                    if (entity.IsRemoved || !entity.Processing)
                        continue;

                    entity.Tick(deltaTime);
                    if (!entity.IsRemoved && entity.Visual is SurvivorPart visual)
                        visual.Tick(deltaTime, this, Transform(entity), entity.Visible);
                }

                Particles.Tick(deltaTime);
                RunTimers();
                running.AddRange(deferred);
                deferred.Clear();
                foreach (Action action in running)
                    action();

                running.Clear();
            }
            finally
            {
                ticking = false;
                Flush();
            }
        }

        public void Draw(IUiCanvas canvas)
        {
            drawOrder.Clear();
            foreach (SurvivorEntity entity in entities)
            {
                if (entity.Visible && !entity.IsRemoved)
                    drawOrder.Add(entity);
            }

            drawOrder.Sort(static (a, b) => a.Layer != b.Layer ? a.Layer.CompareTo(b.Layer) : a.Order.CompareTo(b.Order));
            bool particlesDrawn = false;
            foreach (SurvivorEntity entity in drawOrder)
            {
                if (!particlesDrawn && entity.Layer > ParticleLayer)
                {
                    Particles.Draw(canvas);
                    particlesDrawn = true;
                }

                canvas.PushTransform(entity.Position, entity.Rotation, entity.Scale);
                canvas.PushModulate(entity.Modulate);
                entity.Draw(canvas);
                entity.Visual?.Draw(canvas, entity);
                canvas.PopModulate();
                canvas.PopTransform();
            }

            if (!particlesDrawn)
                Particles.Draw(canvas);
        }

        public void Clear(Predicate<SurvivorEntity> match)
        {
            for (int i = 0; i < entities.Count; i++)
            {
                if (match(entities[i]))
                    entities[i].Remove();
            }

            if (!ticking)
                Flush();
        }

        internal void QueueRemoval(SurvivorEntity entity) => removed.Add(entity);

        private static Matrix3x2 Transform(SurvivorEntity entity)
        {
            return Matrix3x2.CreateScale(entity.Scale) * Matrix3x2.CreateRotation(entity.Rotation) * Matrix3x2.CreateTranslation(entity.Position);
        }

        private void RunTimers()
        {
            for (int i = timers.Count - 1; i >= 0; i--)
            {
                if (timers[i].Due > Time)
                    continue;

                running.Add(timers[i].Action);
                timers.RemoveAt(i);
            }

            running.Reverse();
            foreach (Action action in running)
                action();

            running.Clear();
        }

        private void Flush()
        {
            if (removed.Count == 0)
                return;

            int write = 0;
            for (int read = 0; read < entities.Count; read++)
            {
                SurvivorEntity entity = entities[read];
                if (entity.IsRemoved)
                    entity.Detach();
                else
                    entities[write++] = entity;
            }

            entities.RemoveRange(write, entities.Count - write);
            removed.Clear();
        }
    }
}

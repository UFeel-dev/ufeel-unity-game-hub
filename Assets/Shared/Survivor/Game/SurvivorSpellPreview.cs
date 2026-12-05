using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorSpellPreview : IDisposable
    {
        private const int Seed = 7;
        private const float MaximumStep = 0.05f;
        private const float AroundRange = 150f;

        private readonly SurvivorWorld world = new(seed: Seed);
        private readonly float zoom;
        private readonly Vector2 center;

        public SurvivorSpellPreview(SurvivorSpellDefinition spell, bool isEvolution, ISurvivorUi ui)
        {
            SurvivorSpellFacts facts = SurvivorSpellFacts.Of(spell);
            bool around = facts.AroundCaster || facts.Range < AroundRange;
            world.Add(SurvivorGameManager.ForSpellPreview(spell.Id, around, ui));
            (zoom, center) = Framing(spell.Role, isEvolution, around);
        }

        public void Tick(float deltaTime)
        {
            float step = Math.Min(deltaTime, MaximumStep);
            world.Tick(step, step);
        }

        public void Draw(SurvivorMeshCanvas canvas, Vector2 size)
        {
            Vector2 visible = size / zoom;
            canvas.View = new SurvivorRect(center - (visible / 2f), visible);
            canvas.Begin();
            canvas.PushTransform((size / 2f) - (center * zoom), 0f, new Vector2(zoom, zoom));
            world.Draw(canvas);
            canvas.PopTransform();
            canvas.End();
        }

        public void Dispose() => world.Clear(_ => true);

        private static (float Zoom, Vector2 Center) Framing(SurvivorSpellRole role, bool isEvolution, bool around)
        {
            if (isEvolution)
                return (0.6f, Vector2.Zero);

            if (around)
                return (0.9f, Vector2.Zero);

            return role switch
            {
                SurvivorSpellRole.Area => (0.6f, Vector2.Zero),
                SurvivorSpellRole.Mobility => (0.75f, new Vector2(60f, 0f)),
                SurvivorSpellRole.Control => (0.75f, new Vector2(40f, 0f)),
                _ => (0.9f, new Vector2(70f, 0f)),
            };
        }
    }
}

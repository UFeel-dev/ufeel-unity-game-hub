using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorSpellPreview : IDisposable
    {
        private const int Seed = 7;
        private const float MaximumStep = 0.05f;

        private readonly SurvivorWorld world = new(seed: Seed);
        private readonly SurvivorGameManager game;
        private readonly float zoom;
        private readonly Vector2 center;

        public SurvivorSpellPreview(SurvivorSpellDefinition spell, ISurvivorUi ui)
        {
            SurvivorSpellPreviewScene scene = SurvivorSpellPreviews.For(spell);
            game = world.Add(SurvivorGameManager.ForSpellPreview(spell.Id, scene, ui));
            zoom = scene.Zoom;
            center = scene.Center;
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
            canvas.PushModulate(new Rgba(1f, 1f, 1f, game.SpellPreviewFade));
            world.Draw(canvas);
            canvas.PopModulate();
            canvas.PopTransform();
            canvas.End();
        }

        public void Dispose() => world.Clear(_ => true);
    }
}

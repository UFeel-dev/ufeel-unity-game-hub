using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed partial class SurvivorGameManager
    {
        private const string SpellPreviewDummy = "chaser";
        private const int SpellPreviewSeed = 7;
        private const float SpellPreviewFadeSeconds = 0.2f;

        private SurvivorSpellPreviewScene? previewScene;
        private string? previewSpellId;
        private float previewClock;
        private int previewNextCast;
        private int previewNextGroup;

        private bool IsSpellPreview => previewScene != null;

        public float SpellPreviewFade
        {
            get
            {
                SurvivorSpellPreviewScene? scene = previewScene;
                if (scene == null || scene.Seamless)
                    return 1f;

                float edge = Math.Min(previewClock, scene.Duration - previewClock);
                return Math.Clamp(edge / SpellPreviewFadeSeconds, 0f, 1f);
            }
        }

        public static SurvivorGameManager ForSpellPreview(string spellId, SurvivorSpellPreviewScene scene, ISurvivorUi ui)
        {
            return new SurvivorGameManager(new SurvivorLaunch(Array.Empty<string>(), false, false), ui) { previewSpellId = spellId, previewScene = scene };
        }

        private void TickSpellPreview(float deltaTime)
        {
            if (!IsPlaying)
                BeginSpellPreview();

            SurvivorSpellPreviewScene scene = previewScene!;
            while (pendingDeaths.Count > 0)
                SurvivorBurst.Spawn(World, pendingDeaths.Dequeue().Position, DeathBurstRadius, DeathBurstColor);

            previewClock += deltaTime;
            while (previewNextGroup < scene.Groups.Count && previewClock >= scene.Groups[previewNextGroup].Time)
                SpawnPreviewGroup(scene.Groups[previewNextGroup++]);

            player.SimulatedMovement = scene.Moves.LastOrDefault(move => move.Time <= previewClock)?.Direction ?? Vector2.Zero;
            while (previewNextCast < scene.Casts.Count && previewClock >= scene.Casts[previewNextCast].Time)
                CastPreview(scene.Casts[previewNextCast++]);

            if (previewClock >= scene.Duration)
                RestartSpellPreview();
        }

        private void BeginSpellPreview()
        {
            state = SurvivorGameState.Playing;
            spawnDirector.Processing = false;
            spellController.Voice.Processing = false;
            _ = spellController.BeginRunAsync(listen: false);
            HashSet<string> cast = new(previewScene!.Casts.Select(entry => entry.Spell?.Id ?? previewSpellId!));
            foreach (SurvivorSpellDefinition definition in spellController.SpellDefinitions)
                spellController.SetSpellLevel(definition.Id, cast.Contains(definition.Id) ? 1 : 0);

            RestartSpellPreview();
        }

        private void RestartSpellPreview()
        {
            SurvivorSpellPreviewScene scene = previewScene!;
            ClearRunEntities();
            World.Random.Reseed(SpellPreviewSeed);
            player.ResetForRun(scene.Caster);
            player.ScriptedAim = null;
            player.ScriptedPoints.Clear();
            spellController.ResetCooldowns();
            previewClock = 0f;
            previewNextCast = 0;
            previewNextGroup = 0;
            while (previewNextGroup < scene.Groups.Count && scene.Groups[previewNextGroup].Time <= 0f)
                SpawnPreviewGroup(scene.Groups[previewNextGroup++]);
        }

        private void SpawnPreviewGroup(SurvivorPreviewGroup group)
        {
            SurvivorEnemyDefinition dummy = SurvivorEnemies.All.First(enemy => enemy.Id == SpellPreviewDummy);
            foreach (Vector2 position in group.Positions)
                spawnDirector.SpawnDummy(dummy, position, group.Speed, group.Health, group.Elite);
        }

        private void CastPreview(SurvivorPreviewCast cast)
        {
            player.ScriptedAim = cast.Aim switch
            {
                SurvivorPreviewAim.Point => cast.Point,
                SurvivorPreviewAim.Enemies => EnemyCenter(),
                _ => null,
            };
            player.ScriptedPoints.Clear();
            foreach (Vector2 impact in cast.Impacts)
                player.ScriptedPoints.Enqueue(impact);

            spellController.CastForPreview(cast.Spell?.Id ?? previewSpellId!);
        }

        private Vector2? EnemyCenter()
        {
            IReadOnlyList<SurvivorEnemyBase> enemies = World.Enemies.Enemies;
            if (enemies.Count == 0)
                return null;

            Vector2 sum = Vector2.Zero;
            foreach (SurvivorEnemyBase enemy in enemies)
                sum += enemy.Position;

            return sum / enemies.Count;
        }
    }
}

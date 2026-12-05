using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed partial class SurvivorGameManager
    {
        private const float SpellPreviewLoop = 5f;
        private const float SpellPreviewFirstCast = 0.5f;
        private const float SpellPreviewEchoDelay = 0.7f;
        private const float SpellPreviewMinimumInterval = 1.5f;
        private const float SpellPreviewDummySpeed = 0.2f;
        private const string SpellPreviewDummy = "chaser";

        private static readonly Vector2 SpellPreviewCaster = new(-90f, 0f);

        private static readonly Vector2[] SpellPreviewRing =
        {
            new(130f, 0f),
            new(65f, 113f),
            new(-65f, 113f),
            new(-130f, 0f),
            new(-65f, -113f),
            new(65f, -113f),
        };

        private static readonly Vector2[] SpellPreviewTargets =
        {
            new(150f, -70f),
            new(180f, 0f),
            new(150f, 70f),
            new(240f, -35f),
            new(240f, 35f),
            new(300f, 0f),
        };

        private readonly List<(float Time, string SpellId)> previewCasts = new();
        private string? previewSpellId;
        private bool previewAround;
        private float previewClock;
        private int previewNextCast;

        public static SurvivorGameManager ForSpellPreview(string spellId, bool around, ISurvivorUi ui)
        {
            return new SurvivorGameManager(new SurvivorLaunch(Array.Empty<string>(), false, false), ui) { previewSpellId = spellId, previewAround = around };
        }

        private void TickSpellPreview(float deltaTime)
        {
            if (!IsPlaying)
                BeginSpellPreview();

            player.SimulatedMovement = Vector2.Zero;
            while (pendingDeaths.Count > 0)
                SurvivorBurst.Spawn(World, pendingDeaths.Dequeue().Position, DeathBurstRadius, DeathBurstColor);

            previewClock += deltaTime;
            while (previewNextCast < previewCasts.Count && previewClock >= previewCasts[previewNextCast].Time)
                spellController.CastForPreview(previewCasts[previewNextCast++].SpellId);

            if (previewClock >= SpellPreviewLoop)
                RestartSpellPreview();
        }

        private void BeginSpellPreview()
        {
            string spellId = previewSpellId!;
            SurvivorSpellDefinition spell = spellController.Definition(spellId);
            string? setup = spell.Effect is SurvivorEchoSpellEffect ? SurvivorSpells.Fireball.Id : null;
            state = SurvivorGameState.Playing;
            debugGodMode = true;
            spawnDirector.Processing = false;
            spellController.Voice.Processing = false;
            _ = spellController.BeginRunAsync(listen: false);
            foreach (SurvivorSpellDefinition definition in spellController.SpellDefinitions)
                spellController.SetSpellLevel(definition.Id, definition.Id == spellId || definition.Id == setup ? 1 : 0);

            previewCasts.Clear();
            if (setup != null)
            {
                previewCasts.Add((SpellPreviewFirstCast, setup));
                previewCasts.Add((SpellPreviewFirstCast + SpellPreviewEchoDelay, spellId));
            }
            else
            {
                float interval = Math.Max(SpellPreviewMinimumInterval, spell.CooldownSeconds);
                for (float time = SpellPreviewFirstCast; time < SpellPreviewLoop - 1f; time += interval)
                    previewCasts.Add((time, spellId));
            }

            RestartSpellPreview();
        }

        private void RestartSpellPreview()
        {
            ClearRunEntities();
            player.ResetForRun(previewAround ? Vector2.Zero : SpellPreviewCaster);
            spellController.ResetCooldowns();
            SurvivorEnemyDefinition dummy = SurvivorEnemies.All.First(enemy => enemy.Id == SpellPreviewDummy);
            foreach (Vector2 position in previewAround ? SpellPreviewRing : SpellPreviewTargets)
                spawnDirector.SpawnDummy(dummy, position, SpellPreviewDummySpeed);

            previewClock = 0f;
            previewNextCast = 0;
        }
    }
}

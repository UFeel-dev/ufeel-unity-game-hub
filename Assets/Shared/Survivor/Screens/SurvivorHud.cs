using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public sealed class SurvivorHud : ISurvivorHud
    {
        private const float SpellCellWidth = 188f;
        private const float SpellPanelHeight = 46f;
        private const float SpellPanelGap = 10f;
        private const int EvolutionSpan = 2;
        private const float ExperienceBarWidth = 400f;
        private const float LevelLabelWidth = 120f;
        private const float BossBarWidth = 560f;
        private const float BossBarHeight = 12f;
        private const int ComboVisibleCount = 3;
        private const float BannerDuration = 1.4f;
        private const float BannerPopDuration = 0.15f;

        private readonly SurvivorGameManager game;
        private readonly IUiLayer layer;
        private readonly IUiNode root;
        private readonly IUiNode targetRoot;
        private readonly IUiNode gazeRoot;
        private readonly IUiText time;
        private readonly IUiText score;
        private readonly IUiText controlMode;
        private readonly IUiText voiceInput;
        private readonly IUiText controlKey;
        private readonly IUiText voiceKey;
        private readonly ISurvivorDrawing keys;
        private readonly IUiText encounter;
        private readonly IUiText progression;
        private readonly IUiText combo;
        private readonly IUiText banner;
        private readonly IUiNode progressionPanel;
        private readonly ISurvivorDrawing experienceBar;
        private readonly IUiNode bossPanel;
        private readonly IUiText bossName;
        private readonly ISurvivorDrawing bossBar;
        private readonly UiSkin skin;
        private readonly ISurvivorDrawing vignette;
        private readonly ISurvivorDrawing targetMarker;
        private readonly ISurvivorDrawing gazeZone;
        private readonly ISurvivorDrawing gazeGrid;
        private readonly IUiGazeMarker gazeMarker;
        private readonly List<IUiIcon> healthIcons = new();
        private readonly Dictionary<string, SurvivorSpellIndicator> spellIndicators = new(StringComparer.OrdinalIgnoreCase);
        private readonly List<SurvivorSpellIndicator> orderedSpellIndicators = new();
        private readonly Func<SurvivorSpellDefinition, string> spellName;

        private Vector2 laidOut;
        private (string Name, int Permille)? shownBoss;
        private int shownCombo;
        private (bool Mouse, string Language)? shownControlMode;
        private (int Column, int Row)? shownGazeCell;
        private (bool Enabled, string Language)? shownVoiceInput;
        private (int Seconds, int Score, int Health, int MaxHealth)? shownStats;
        private (int Level, int Experience, int Needed, string Language)? shownProgression;
        private (int Wave, bool IsBreak, SurvivorWaveEvent Event, string Language)? shownWave;
        private float experienceProgress;
        private float comboPop;
        private float bannerTime = BannerDuration;
        private float vignetteTime;
        private int unlockCounter;

        public SurvivorHud(
            ISurvivorUiBackend backend,
            SurvivorGameManager game,
            int maxHealth,
            IReadOnlyList<SurvivorSpellDefinition> spells,
            Func<SurvivorSpellDefinition, string> spellName,
            Func<SurvivorSpellDefinition, bool> isEvolution)
        {
            this.game = game;
            this.spellName = spellName;
            IUiLayer targetLayer = backend.Layer("SurvivorTarget", UiLayerOrder.Target);
            targetRoot = targetLayer.Group(new UiRect(Vector2.Zero, targetLayer.Size));
            targetRoot.Visible = false;
            targetMarker = backend.Drawing(targetLayer, new UiRect(0f, 0f, 1f, 1f), targetRoot);
            targetMarker.Visible = false;

            layer = backend.Layer("SurvivorHud", UiLayerOrder.Hud);
            root = layer.Group(new UiRect(Vector2.Zero, layer.Size));
            skin = UiSkin.Current;
            time = layer.Text(default, 46f, true, TextAlign.TopRight, UiPalette.Text, root);
            score = layer.Text(default, 26f, false, TextAlign.TopRight, UiPalette.TextDim, root);
            keys = backend.Drawing(layer, default, root);
            controlKey = layer.Text(default, UiType.Tiny, true, TextAlign.Center, UiPalette.Text, root);
            voiceKey = layer.Text(default, UiType.Tiny, true, TextAlign.Center, UiPalette.Text, root);
            controlMode = layer.Text(default, UiType.Small, false, TextAlign.Left, UiPalette.TextDim, root);
            voiceInput = layer.Text(default, UiType.Small, false, TextAlign.Left, UiPalette.TextDim, root);
            encounter = layer.Text(default, UiType.Small, true, TextAlign.Right, UiPalette.Accent, root);
            for (int i = 0; i < maxHealth; i++)
                healthIcons.Add(layer.Icon(default, UiIcon.Heart, UiPalette.Danger, root));

            foreach (SurvivorSpellDefinition spell in spells)
            {
                bool evolution = isEvolution(spell);
                SurvivorSpellIndicator indicator = new(backend, layer, root, spell, spellName, evolution, SpanWidth(evolution ? EvolutionSpan : 1), SpellPanelHeight);
                if (indicator.IsUnlocked)
                    indicator.UnlockOrder = ++unlockCounter;

                spellIndicators.Add(spell.Id, indicator);
                orderedSpellIndicators.Add(indicator);
            }

            progressionPanel = layer.Group(default, false, root);
            experienceBar = backend.Drawing(layer, default, progressionPanel);
            progression = layer.Text(default, 22f, true, TextAlign.Right, UiPalette.Text, progressionPanel);

            combo = layer.Text(default, UiType.Heading, true, TextAlign.Right, UiPalette.Accent, root);
            combo.Visible = false;
            banner = layer.Text(default, UiType.Display, true, TextAlign.Center, UiPalette.Warning, root);
            banner.Visible = false;

            bossPanel = layer.Group(default, false, root);
            bossBar = backend.Drawing(layer, default, bossPanel);
            bossName = layer.Text(default, UiType.Small, true, TextAlign.Center, UiPalette.Danger, bossPanel);
            bossPanel.Visible = false;

            vignette = backend.Drawing(layer, default, root);
            vignette.Visible = false;

            IUiLayer gazeLayer = backend.Layer("SurvivorGaze", UiLayerOrder.Gaze);
            gazeRoot = gazeLayer.Group(new UiRect(Vector2.Zero, gazeLayer.Size));
            gazeZone = backend.Drawing(gazeLayer, new UiRect(Vector2.Zero, gazeLayer.Size), gazeRoot);
            gazeZone.Visible = false;
            gazeGrid = backend.Drawing(gazeLayer, new UiRect(Vector2.Zero, gazeLayer.Size), gazeRoot);
            gazeGrid.Visible = false;
            gazeMarker = gazeLayer.GazeMarker();
            root.Visible = false;
            Layout();
        }

        public void SetBoss(string? name, float healthRatio)
        {
            if (name == null)
            {
                bossPanel.Visible = false;
                shownBoss = null;
                return;
            }

            (string, int) key = (name, (int)MathF.Round(Math.Clamp(healthRatio, 0f, 1f) * 1000f));
            if (shownBoss == key)
                return;

            shownBoss = key;
            bossPanel.Visible = true;
            bossName.Text = name;
            PlaceBossFill();
        }

        public void SetVisible(bool visible)
        {
            root.Visible = visible;
            targetRoot.Visible = visible;
            if (!visible)
            {
                targetMarker.Visible = false;
                banner.Visible = false;
                bannerTime = BannerDuration;
            }

            RefreshLanguage();
        }

        public void RefreshLanguage()
        {
            foreach (SurvivorSpellIndicator indicator in orderedSpellIndicators)
                indicator.RefreshName();

            shownBoss = null;
            shownControlMode = null;
            shownVoiceInput = null;
            shownProgression = null;
            shownWave = null;
        }

        public void Tick(float deltaTime)
        {
            if (layer.Size != laidOut)
                Layout();

            if (vignette.Visible)
            {
                vignetteTime += deltaTime;
                DrawVignette();
            }

            foreach (SurvivorSpellIndicator indicator in orderedSpellIndicators)
                indicator.TickFlash(deltaTime);

            comboPop = MathF.Max(0f, comboPop - deltaTime);
            combo.Scale = 1f + (comboPop * 2.5f);

            if (bannerTime >= BannerDuration)
                return;

            bannerTime += deltaTime;
            float pop = Math.Clamp(bannerTime / BannerPopDuration, 0f, 1f);
            banner.Scale = 1.8f + ((1f - 1.8f) * pop);
            banner.Alpha = Math.Clamp((BannerDuration - bannerTime) / 0.4f, 0f, 1f);
            banner.Visible = bannerTime < BannerDuration;
        }

        public void SetCombo(int count)
        {
            combo.Visible = count >= ComboVisibleCount;
            if (count == shownCombo)
                return;

            if (count > shownCombo)
                comboPop = 0.08f;

            shownCombo = count;
            combo.Text = $"Combo x{count}";
            Rgba color = count >= 50 ? UiPalette.Danger : UiPalette.Warning;
            combo.Color = count >= 10 ? color : UiPalette.Accent;
        }

        public void ShowBanner(string text, Rgba color)
        {
            banner.Text = text;
            banner.Color = color;
            banner.Visible = true;
            bannerTime = 0f;
        }

        public void SetTarget(SurvivorEnemyBase? target)
        {
            if (!root.Visible || target == null || !target.IsActive)
            {
                targetMarker.Visible = false;
                return;
            }

            SurvivorTargetMarker.Draw(targetMarker.Canvas, game.World.Input.WorldToScreen(target.Position), layer.Size);
            targetMarker.Visible = true;
        }

        public void SetGaze((float X, float Y)? gazePoint, bool steering, float deltaTime)
        {
            gazeZone.Visible = gazePoint.HasValue && steering;
            gazeMarker.Show(gazePoint, 0f, deltaTime);
        }

        public void SetGazeGrid(bool visible, int column, int row)
        {
            gazeGrid.Visible = visible;
            if (!visible || shownGazeCell == (column, row))
                return;

            shownGazeCell = (column, row);
            DrawGazeGrid(column, row);
        }

        public void SetControlMode(bool mouseControl)
        {
            (bool, string) key = (mouseControl, LanguageKey);
            if (shownControlMode == key)
                return;

            shownControlMode = key;
            string mode = mouseControl
                ? SurvivorLocalization.Text("mouse", "souris")
                : SurvivorLocalization.Text("eyes or keys", "yeux ou clavier");
            string movement = SurvivorLocalization.Text("Move", "Déplacement");
            controlMode.Text = $"{movement}: {mode}";
            controlKey.Text = HubServices.Keys.Label(KeyAction.FreeMouse);
            controlMode.Color = UiPalette.TextDim;
            DrawKeys();
        }

        public void SetVoiceInput(bool enabled)
        {
            (bool, string) shown = (enabled, LanguageKey);
            if (shownVoiceInput == shown)
                return;

            shownVoiceInput = shown;
            string key = HubServices.Keys.Label(KeyAction.ToggleVoiceInput);
            voiceInput.Text = enabled
                ? SurvivorLocalization.Text("Voice on", "Voix activée")
                : SurvivorLocalization.Text("Voice off", "Voix coupée");
            voiceKey.Text = key;
            voiceInput.Color = enabled ? UiPalette.TextDim : UiPalette.Warning;
            DrawKeys();
        }

        public void SetStats(float survivalTime, int score, int health, int maxHealth)
        {
            int totalSeconds = (int)MathF.Floor(survivalTime);
            (int, int, int, int) key = (totalSeconds, score, health, maxHealth);
            if (shownStats == key)
                return;

            shownStats = key;
            time.Text = $"{(totalSeconds / 60).ToString("00", CultureInfo.InvariantCulture)}:{(totalSeconds % 60).ToString("00", CultureInfo.InvariantCulture)}";
            this.score.Text = score.ToString(CultureInfo.InvariantCulture);

            while (healthIcons.Count < maxHealth)
            {
                healthIcons.Add(layer.Icon(default, UiIcon.Heart, UiPalette.Danger, root));
                PlaceHealthIcon(healthIcons.Count - 1);
            }

            for (int i = 0; i < healthIcons.Count; i++)
            {
                healthIcons[i].Visible = i < maxHealth;
                healthIcons[i].Color = i < health ? UiPalette.Danger : UiPalette.TextFaint;
            }

            vignette.Visible = health == 1;
            if (!vignette.Visible)
                vignetteTime = 0f;
        }

        public void SetProgression(int level, int experience, int experienceToNextLevel)
        {
            (int, int, int, string) key = (level, experience, experienceToNextLevel, LanguageKey);
            if (shownProgression == key)
                return;

            shownProgression = key;
            progression.Text = SurvivorLocalization.Text($"Level {level}", $"Niveau {level}");
            experienceProgress = Math.Clamp((float)experience / experienceToNextLevel, 0f, 1f);
            PlaceExperienceFill();
        }

        public void SetWave(float survivalTime, SurvivorWaveEvent waveEvent)
        {
            bool isBreak = SurvivorWaves.IsBreak(survivalTime);
            (int, bool, SurvivorWaveEvent, string) key = (SurvivorWaves.Number(survivalTime), isBreak, waveEvent, LanguageKey);
            if (shownWave == key)
                return;

            shownWave = key;
            encounter.Text = SurvivorLocalization.WaveLabel(SurvivorWaves.Number(survivalTime), isBreak, waveEvent);
            Rgba color = isBreak ? UiPalette.TextDim : UiPalette.Accent;
            encounter.Color = waveEvent == SurvivorWaveEvent.DoubleExperience ? UiPalette.Warning : color;
        }

        public void SetSpellCooldown(string spellId, float remaining, float duration)
        {
            if (!spellIndicators.TryGetValue(spellId, out SurvivorSpellIndicator? indicator))
                throw new KeyNotFoundException($"No Survivor HUD indicator exists for spell '{spellId}'.");

            indicator.SetCooldown(remaining, duration);
        }

        public void FlashSpell(string spellId)
        {
            if (spellIndicators.TryGetValue(spellId, out SurvivorSpellIndicator? indicator))
                indicator.Flash();
        }

        public void SetSpellLevel(string spellId, int level)
        {
            if (!spellIndicators.TryGetValue(spellId, out SurvivorSpellIndicator? indicator))
                throw new KeyNotFoundException($"No Survivor HUD indicator exists for spell '{spellId}'.");

            if (!indicator.IsUnlocked && level > 0)
                indicator.UnlockOrder = ++unlockCounter;

            indicator.SetLevel(level);
            LayoutSpellIndicators();
        }

        internal static UiRect Place(Vector2 parent, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            Vector2 min = position - (size * pivot);
            return new UiRect((anchor.X * parent.X) + min.X, ((1f - anchor.Y) * parent.Y) - min.Y - size.Y, size.X, size.Y);
        }

        private static string LanguageKey => SurvivorLocalization.Text("en", "fr");

        private static float SpanWidth(int cells) => (cells * SpellCellWidth) + ((cells - 1) * SpellPanelGap);

        private static float PackRows(List<SurvivorSpellIndicator> indicators, int span, int columns, Vector2 screen, float y)
        {
            if (indicators.Count == 0)
                return y;

            int perRow = Math.Max(1, columns / span);
            int rows = (indicators.Count + perRow - 1) / perRow;
            int index = 0;
            for (int row = 0; row < rows; row++)
            {
                int count = (indicators.Count / rows) + (row < indicators.Count % rows ? 1 : 0);
                float step = SpanWidth(span) + SpellPanelGap;
                float left = -SpanWidth(count * span) / 2f;
                for (int i = 0; i < count; i++)
                {
                    Vector2 position = new(left + (i * step) + (SpanWidth(span) / 2f), y + (row * (SpellPanelHeight + SpellPanelGap)));
                    indicators[index++].Rect = Place(screen, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), position, new Vector2(SpanWidth(span), SpellPanelHeight));
                }
            }

            return y + (rows * (SpellPanelHeight + SpellPanelGap));
        }

        private void Layout()
        {
            Vector2 screen = layer.Size;
            laidOut = screen;
            const float margin = UiType.Margin;
            root.Rect = new UiRect(Vector2.Zero, screen);
            time.Rect = Place(screen, Vector2.One, Vector2.One, new Vector2(-margin, -margin + 14f), new Vector2(300f, 58f));
            score.Rect = Place(screen, Vector2.One, Vector2.One, new Vector2(-margin, -margin - 44f), new Vector2(300f, 34f));
            keys.Rect = new UiRect(Vector2.Zero, screen);
            DrawKeys();
            encounter.Rect = Place(screen, Vector2.One, Vector2.One, new Vector2(-margin, -margin - 84f), new Vector2(360f, 28f));
            for (int i = 0; i < healthIcons.Count; i++)
                PlaceHealthIcon(i);

            LayoutSpellIndicators();
            combo.Rect = Place(screen, Vector2.One, Vector2.One, new Vector2(-margin, -margin - 124f), new Vector2(260f, 44f));
            banner.Rect = Place(screen, new Vector2(0.5f, 0.3f), new Vector2(0.5f, 0.3f), Vector2.Zero, new Vector2(900f, 110f));

            bossPanel.Rect = Place(screen, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -110f), new Vector2(BossBarWidth, 52f));
            bossName.Rect = new UiRect(0f, 0f, BossBarWidth, 28f);
            bossBar.Rect = new UiRect(Vector2.Zero, bossPanel.Rect.Size);
            PlaceBossFill();

            vignette.Rect = new UiRect(Vector2.Zero, screen);
            targetRoot.Rect = new UiRect(Vector2.Zero, screen);
            gazeRoot.Rect = new UiRect(Vector2.Zero, screen);
            gazeZone.Rect = new UiRect(Vector2.Zero, screen);
            gazeGrid.Rect = new UiRect(Vector2.Zero, screen);
            shownGazeCell = null;
            Vector2 half = screen * SurvivorGazeGrid.CenterHalfSize / 2f;
            SurvivorMeshCanvas zone = gazeZone.Canvas;
            zone.Begin();
            zone.Rect(new SurvivorRect((screen / 2f) - half, half * 2f), new Rgba(UiPalette.Text, 0.18f), false, 2f);
            zone.End();
        }

        private void DrawGazeGrid(int column, int row)
        {
            Vector2 half = layer.Size / 2f;
            Vector2 Screen(float x, float y) => half + new Vector2(x * half.X, y * half.Y);
            Vector2 Edge(float angle, float extent)
            {
                float x = MathF.Cos(angle);
                float y = MathF.Sin(angle);
                float scale = extent / MathF.Max(MathF.Abs(x), MathF.Abs(y));
                return Screen(x * scale, y * scale);
            }

            Rgba active = new(UiPalette.Accent, 0.14f);
            Rgba line = new(UiPalette.Text, 0.3f);
            const float stop = SurvivorGazeGrid.CenterHalfSize;
            const float sector = SurvivorGazeGrid.SectorAngle;
            SurvivorRect stopRect = new(Screen(-stop, -stop), Screen(stop, stop) - Screen(-stop, -stop));
            SurvivorMeshCanvas canvas = gazeGrid.Canvas;
            canvas.Begin();
            if (column == 0 && row == 0)
            {
                canvas.Rect(stopRect, active);
            }
            else
            {
                float direction = MathF.Atan2(row, column);
                List<Vector2> cell = new() { half, Edge(direction - (sector / 2f), 1f) };
                if (column != 0 && row != 0)
                    cell.Add(Screen(column, row));

                cell.Add(Edge(direction + (sector / 2f), 1f));
                canvas.Polygon(cell.ToArray(), active);
            }

            for (int i = 0; i < 8; i++)
                canvas.Line(Edge((i + 0.5f) * sector, stop), Edge((i + 0.5f) * sector, 1f), line, 2f);

            canvas.Rect(stopRect, line, false, 2f);
            canvas.End();
        }

        private void LayoutSpellIndicators()
        {
            Vector2 screen = layer.Size;
            List<SurvivorSpellIndicator> unlocked = orderedSpellIndicators.FindAll(indicator => indicator.IsUnlocked);
            unlocked.Sort((first, second) => first.UnlockOrder.CompareTo(second.UnlockOrder));
            int columns = Math.Max(EvolutionSpan, (int)MathF.Floor((screen.X - (UiType.Margin * 2f) + SpellPanelGap) / (SpellCellWidth + SpellPanelGap)));
            float y = UiType.Margin;
            y = PackRows(unlocked.FindAll(indicator => !indicator.IsEvolution), 1, columns, screen, y);
            y = PackRows(unlocked.FindAll(indicator => indicator.IsEvolution), EvolutionSpan, columns, screen, y);

            const float width = (2f * LevelLabelWidth) + ExperienceBarWidth;
            progressionPanel.Rect = Place(screen, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, y), new Vector2(width, 34f));
            progression.Rect = new UiRect(0f, 0f, LevelLabelWidth - 16f, 34f);
            experienceBar.Rect = new UiRect(0f, 0f, width, 34f);
            PlaceExperienceFill();
        }

        private void PlaceExperienceFill()
        {
            UiRect track = new(LevelLabelWidth, 11f, ExperienceBarWidth, 12f);
            SurvivorMeshCanvas canvas = experienceBar.Canvas;
            canvas.Begin();
            SurvivorSigil.Chamfer(canvas, track, 4f, new Rgba(UiPalette.Backdrop, 0.9f), new Rgba(skin.Accent, 0.35f), 1f);
            if (experienceProgress > 0f)
                SurvivorSigil.Chamfer(canvas, new UiRect(track.X + 2f, track.Y + 2f, MathF.Max(8f, (track.Width - 4f) * experienceProgress), track.Height - 4f), 3f, skin.Accent);

            canvas.End();
        }

        private void PlaceBossFill()
        {
            float ratio = shownBoss?.Permille / 1000f ?? 1f;
            UiRect track = new(0f, 32f, BossBarWidth, BossBarHeight);
            SurvivorMeshCanvas canvas = bossBar.Canvas;
            canvas.Begin();
            SurvivorSigil.Chamfer(canvas, track, 4f, new Rgba(UiPalette.Backdrop, 0.9f), new Rgba(UiPalette.Danger, 0.4f), 1f);
            if (ratio > 0f)
                SurvivorSigil.Chamfer(canvas, new UiRect(track.X + 2f, track.Y + 2f, MathF.Max(8f, (track.Width - 4f) * ratio), track.Height - 4f), 3f, UiPalette.Danger);

            canvas.End();
        }

        private void PlaceHealthIcon(int index)
        {
            int row = index / 5;
            int column = index % 5;
            healthIcons[index].Rect = Place(layer.Size, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(UiType.Margin + (column * 30f), -UiType.Margin - 112f - (row * 28f)), new Vector2(24f, 24f));
        }

        private void DrawKeys()
        {
            const float margin = UiType.Margin;
            const float capHeight = 30f;
            SurvivorMeshCanvas canvas = keys.Canvas;
            canvas.Begin();
            float y = margin;
            foreach ((IUiText cap, IUiText label) in new[] { (controlKey, controlMode), (voiceKey, voiceInput) })
            {
                float capWidth = MathF.Max(32f, cap.Measure(cap.Text).X + 18f);
                UiRect rect = new(margin, y, capWidth, capHeight);
                cap.Rect = rect;
                label.Rect = new UiRect(margin + capWidth + 10f, y, 420f, capHeight);
                if (cap.Text.Length > 0)
                    SurvivorSigil.Chamfer(canvas, rect, 5f, new Rgba(0.2f, 0.24f, 0.24f, 0.9f));

                y += capHeight + 8f;
            }

            canvas.End();
        }

        private void DrawVignette()
        {
            const int layers = 10;
            const float layerWidth = 9f;
            Vector2 size = layer.Size;
            float pulse = 0.55f + (0.45f * MathF.Sin(vignetteTime * 5f));
            SurvivorMeshCanvas canvas = vignette.Canvas;
            canvas.Begin();
            for (int i = 0; i < layers; i++)
            {
                float inset = (i + 0.5f) * layerWidth;
                float alpha = 0.16f * pulse * (1f - ((float)i / layers));
                canvas.Rect(new SurvivorRect(new Vector2(inset, inset), size - new Vector2(inset * 2f, inset * 2f)), new Rgba(0.85f, 0.05f, 0.08f, alpha), false, layerWidth);
            }

            canvas.End();
        }
    }
}

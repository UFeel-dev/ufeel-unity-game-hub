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
        private const float SpellPanelWidth = 128f;
        private const float EvolutionPanelWidth = 210f;
        private const float SpellPanelHeight = 58f;
        private const float SpellPanelGap = 6f;
        private const int MaxSpellColumns = 8;
        private const float ExperienceBarWidth = 320f;
        private const float BossBarWidth = 560f;
        private const float BossBarHeight = 12f;
        private const int ComboVisibleCount = 3;
        private const float BannerDuration = 1.4f;
        private const float BannerPopDuration = 0.15f;
        private static readonly Rgba PanelColor = new(UiPalette.Backdrop, 0.88f);

        private readonly SurvivorGameManager game;
        private readonly IUiLayer layer;
        private readonly IUiNode root;
        private readonly IUiNode targetRoot;
        private readonly IUiNode gazeRoot;
        private readonly IUiText stats;
        private readonly IUiText controlMode;
        private readonly IUiText voiceInput;
        private readonly IUiText encounter;
        private readonly IUiText progression;
        private readonly IUiText combo;
        private readonly IUiText banner;
        private readonly IUiBox progressionPanel;
        private readonly IUiBox experienceTrack;
        private readonly IUiBox experienceFill;
        private readonly IUiBox bossPanel;
        private readonly IUiText bossName;
        private readonly IUiBox bossTrack;
        private readonly IUiBox bossFill;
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
            stats = layer.Text(default, UiType.Heading, true, TextAlign.TopRight, UiPalette.Text, root);
            controlMode = layer.Text(default, UiType.Tiny, true, TextAlign.Left, UiPalette.TextDim, root);
            voiceInput = layer.Text(default, UiType.Tiny, true, TextAlign.Left, UiPalette.TextDim, root);
            encounter = layer.Text(default, UiType.Small, true, TextAlign.Left, UiPalette.Accent, root);
            for (int i = 0; i < maxHealth; i++)
                healthIcons.Add(layer.Icon(default, UiIcon.Heart, UiPalette.Danger, root));

            Rgba legendary = SurvivorLocalization.RarityColor(SurvivorUpgradeRarity.Legendary);
            foreach (SurvivorSpellDefinition spell in spells)
            {
                bool evolution = isEvolution(spell);
                SurvivorSpellIndicator indicator = new(layer, root, spell, spellName, evolution, evolution ? EvolutionPanelWidth : SpellPanelWidth, SpellPanelHeight, PanelColor, legendary);
                if (indicator.IsUnlocked)
                    indicator.UnlockOrder = ++unlockCounter;

                spellIndicators.Add(spell.Id, indicator);
                orderedSpellIndicators.Add(indicator);
            }

            progressionPanel = layer.Rounded(default, new Rgba(UiPalette.Backdrop, 0.84f), 8f, root);
            progression = layer.Text(default, UiType.Tiny, true, TextAlign.Center, UiPalette.Text, progressionPanel);
            experienceTrack = layer.Solid(default, UiPalette.Line, progressionPanel);
            experienceFill = layer.Solid(default, UiPalette.Accent, progressionPanel);

            combo = layer.Text(default, UiType.Heading, true, TextAlign.Center, UiPalette.Accent, root);
            combo.Visible = false;
            banner = layer.Text(default, UiType.Display, true, TextAlign.Center, UiPalette.Warning, root);
            banner.Visible = false;

            bossPanel = layer.Rounded(default, new Rgba(UiPalette.Backdrop, 0.88f), 8f, root);
            bossName = layer.Text(default, UiType.Small, true, TextAlign.Center, UiPalette.Danger, bossPanel);
            bossTrack = layer.Solid(default, UiPalette.Line, bossPanel);
            bossFill = layer.Solid(default, UiPalette.Danger, bossPanel);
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
            combo.Text = $"COMBO x{count}";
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
                ? SurvivorLocalization.Text("MOUSE", "SOURIS")
                : SurvivorLocalization.Text("EYE / KEYS", "YEUX / CLAV.");
            string movement = SurvivorLocalization.Text("MOVE", "DÉPL.");
            controlMode.Text = $"{movement}: {mode} ({HubServices.Keys.Label(KeyAction.FreeMouse)})";
            controlMode.Color = mouseControl ? UiPalette.Accent : UiPalette.TextDim;
        }

        public void SetVoiceInput(bool enabled)
        {
            (bool, string) shown = (enabled, LanguageKey);
            if (shownVoiceInput == shown)
                return;

            shownVoiceInput = shown;
            string key = HubServices.Keys.Label(KeyAction.ToggleVoiceInput);
            voiceInput.Text = enabled
                ? SurvivorLocalization.Text($"VOICE ON ({key})", $"VOIX ON ({key})")
                : SurvivorLocalization.Text($"VOICE OFF ({key})", $"VOIX OFF ({key})");
            voiceInput.Color = enabled ? UiPalette.Accent : UiPalette.TextDim;
        }

        public void SetStats(float survivalTime, int score, int health, int maxHealth)
        {
            int totalSeconds = (int)MathF.Floor(survivalTime);
            (int, int, int, int) key = (totalSeconds, score, health, maxHealth);
            if (shownStats == key)
                return;

            shownStats = key;
            string time = $"{(totalSeconds / 60).ToString("00", CultureInfo.InvariantCulture)}:{(totalSeconds % 60).ToString("00", CultureInfo.InvariantCulture)}";
            stats.Text = $"{time}   {score.ToString("0000", CultureInfo.InvariantCulture)}";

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
            string levelLabel = SurvivorLocalization.Text("LVL", "NIV");
            progression.Text = $"{levelLabel} {level}  {experience}/{experienceToNextLevel} XP";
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

        private static float PackRow(List<SurvivorSpellIndicator> indicators, float width, float availableWidth, Vector2 screen, float y)
        {
            if (indicators.Count == 0)
                return y;

            int columns = Math.Min(indicators.Count, Math.Min(MaxSpellColumns, Math.Max(1, (int)MathF.Floor((availableWidth + SpellPanelGap) / (width + SpellPanelGap)))));
            int rows = (int)MathF.Ceiling((float)indicators.Count / columns);
            for (int i = 0; i < indicators.Count; i++)
            {
                int row = i / columns;
                int inRow = Math.Min(columns, indicators.Count - (row * columns));
                float rowWidth = (inRow * width) + ((inRow - 1) * SpellPanelGap);
                float x = (-rowWidth / 2f) + (width / 2f) + ((i % columns) * (width + SpellPanelGap));
                indicators[i].Rect = Place(screen, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(x, y + (row * (SpellPanelHeight + SpellPanelGap))), new Vector2(width, SpellPanelHeight));
            }

            return y + (rows * (SpellPanelHeight + SpellPanelGap));
        }

        private void Layout()
        {
            Vector2 screen = layer.Size;
            laidOut = screen;
            const float margin = UiType.Margin;
            root.Rect = new UiRect(Vector2.Zero, screen);
            stats.Rect = Place(screen, Vector2.One, Vector2.One, new Vector2(-margin, -margin), new Vector2(300f, 52f));
            controlMode.Rect = Place(screen, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(margin, -margin - 32f), new Vector2(260f, 24f));
            voiceInput.Rect = Place(screen, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(margin, -margin - 56f), new Vector2(380f, 24f));
            encounter.Rect = Place(screen, Vector2.Zero, Vector2.Zero, new Vector2(margin, margin), new Vector2(300f, 28f));
            for (int i = 0; i < healthIcons.Count; i++)
                PlaceHealthIcon(i);

            LayoutSpellIndicators();
            combo.Rect = Place(screen, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-margin, margin), new Vector2(260f, 44f));
            banner.Rect = Place(screen, new Vector2(0.5f, 0.3f), new Vector2(0.5f, 0.3f), Vector2.Zero, new Vector2(900f, 110f));

            bossPanel.Rect = Place(screen, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -110f), new Vector2(BossBarWidth + 24f, 52f));
            Vector2 boss = bossPanel.Rect.Size;
            bossName.Rect = Place(boss, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 2f), new Vector2(BossBarWidth, 24f));
            bossTrack.Rect = Place(boss, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -10f), new Vector2(BossBarWidth, BossBarHeight));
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
            float availableWidth = MathF.Max(EvolutionPanelWidth, screen.X - (UiType.Margin * 2f));
            float y = UiType.Margin;
            y = PackRow(unlocked.FindAll(indicator => !indicator.IsEvolution), SpellPanelWidth, availableWidth, screen, y);
            y = PackRow(unlocked.FindAll(indicator => indicator.IsEvolution), EvolutionPanelWidth, availableWidth, screen, y);

            progressionPanel.Rect = Place(screen, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, y), new Vector2(ExperienceBarWidth + 32f, 48f));
            Vector2 panel = progressionPanel.Rect.Size;
            progression.Rect = Place(panel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 4f), new Vector2(ExperienceBarWidth, 24f));
            experienceTrack.Rect = Place(panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -10f), new Vector2(ExperienceBarWidth, 6f));
            PlaceExperienceFill();
        }

        private void PlaceExperienceFill()
        {
            UiRect full = Place(progressionPanel.Rect.Size, new Vector2(0.5f, 1f), new Vector2(0f, 1f), new Vector2(-ExperienceBarWidth / 2f, -10f), new Vector2(ExperienceBarWidth, 6f));
            experienceFill.Rect = new UiRect(full.X, full.Y, full.Width * experienceProgress, full.Height);
        }

        private void PlaceBossFill()
        {
            float ratio = shownBoss?.Permille / 1000f ?? 1f;
            UiRect full = Place(bossPanel.Rect.Size, new Vector2(0.5f, 1f), new Vector2(0f, 1f), new Vector2(-BossBarWidth / 2f, -10f), new Vector2(BossBarWidth, BossBarHeight));
            bossFill.Rect = new UiRect(full.X, full.Y, full.Width * ratio, full.Height);
        }

        private void PlaceHealthIcon(int index)
        {
            int row = index / 5;
            int column = index % 5;
            healthIcons[index].Rect = Place(layer.Size, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(UiType.Margin + (column * 30f), -UiType.Margin - 112f - (row * 28f)), new Vector2(24f, 24f));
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

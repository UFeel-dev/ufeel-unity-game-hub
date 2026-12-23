using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using GameHub.Common;
using GameHub.EscapeRoom;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public sealed partial class SurvivorGameManager : SurvivorEntity
    {
        private const int UpgradeChoiceCount = 3;
        private const float PlayerDamageCooldown = 0.85f;
        private const float PlayerHurtShake = 0.6f;
        private const float HudTargetInterval = 0.1f;
        private const int DeathsPerFrame = 32;
        private const float DeathBurstRadius = 42f;
        private const float HeartbeatInterval = 0.85f;
        private const float AnnounceAfterSeconds = 5f;
        private const int RecentDeathCapacity = 32;
        private const float BossWarningSeconds = 10f;
        private const float BossVictoryDelay = 2.5f;
        private const float BossPhaseShake = 0.6f;
        private const string StageArgument = "--survivor-stage=";

        private static readonly Rgba DeathBurstColor = new(1f, 0.92f, 0.7f);

        private readonly SurvivorLaunch launch;
        private readonly ISurvivorUi ui;
        private readonly SurvivorScoreManager score = new();
        private readonly SurvivorRunProgression progression = new();
        private readonly SurvivorHealth playerHealth = new();
        private readonly HashSet<string> seenEnemies = new();
        private readonly Queue<(Vector2 Position, float Time)> recentDeaths = new();
        private readonly Queue<(Vector2 Position, int Experience, SurvivorSound Sound, bool Chest)> pendingDeaths = new();
        private SurvivorUpgradeController upgradeController = null!;
        private SurvivorPlayerController player = null!;
        private SurvivorSpellController spellController = null!;
        private SurvivorSpawnDirector spawnDirector = null!;
        private SurvivorArena arena = null!;
        private SurvivorMusic music = null!;
        private ISurvivorHud? hud;
        private ISurvivorScreen? activeScreen;
        private ISurvivorScreen? resultsScreen;
        private Action? reopenScreen;
        private Action<int>? screenSelected;
        private IReadOnlyList<SurvivorUpgradeDefinition> currentUpgradeChoices = Array.Empty<SurvivorUpgradeDefinition>();
        private int pendingUpgrades;
        private int pendingChests;
        private float playerDamageCooldown;
        private SurvivorGameState state = SurvivorGameState.Menu;
        private bool gameEntered;
        private SurvivorEnemyBase? hudTarget;
        private float hudTargetTimer;
        private float heartbeatTimer;
        private SurvivorStageDefinition stage = null!;
        private SurvivorBossBase? boss;
        private bool bossWarned;
        private bool bossDefeated;
        private int bossIndex;
        private float bossDefeatedTime;

        public SurvivorGameManager(SurvivorLaunch launch, ISurvivorUi ui)
        {
            this.launch = launch;
            this.ui = ui;
        }

        public SurvivorRunStats Stats { get; } = new();

        public SurvivorSpellStats SpellStats { get; } = new();

        public bool IsPlaying => state == SurvivorGameState.Playing;

        public bool IsRunInProgress =>
            state is SurvivorGameState.Playing or SurvivorGameState.UpgradeSelection or SurvivorGameState.Paused;

        public float SurvivalTime => score.SurvivalTime;

        public int Level => progression.Level;

        public int Kills => score.EnemiesDefeated;

        public SurvivorSpawnDirector SpawnDirector => spawnDirector;

        public SurvivorStageDefinition Stage => stage;

        public SurvivorPlayerController Player => player;

        public SurvivorHealth PlayerHealth => playerHealth;

        public SurvivorSpellController Spells => spellController;

        public bool IsBossFight => boss != null && boss.IsActive && boss.IsAlive;

        protected override void OnAdded()
        {
            World.Game = this;
            foreach (SurvivorStageDefinition candidate in SurvivorStages.All)
            {
                string? stageError = candidate.ValidationError();
                if (stageError != null)
                {
                    HubServices.Log.Failure($"Survivor stage '{candidate.Id}' is invalid: {stageError}.");
                    Processing = false;
                    return;
                }
            }

            stage = StageFromArguments() ??
                SurvivorStages.All.FirstOrDefault(candidate => candidate.Id == SurvivorMetaProgress.LastStage && SurvivorMetaProgress.IsUnlocked(candidate)) ??
                SurvivorStages.All[0];

            music = new SurvivorMusic(World.Sounds.Output);
            playerHealth.Reset();
            arena = World.Add(new SurvivorArena());
            player = World.Add(SurvivorScenes.Player());
            World.Player = player;
            SurvivorSpeechCommandAdapter voice = World.Add(new SurvivorSpeechCommandAdapter(SurvivorVoiceDefaults.Tuning) { WarnsUnknownWords = launch.IsDebugBuild });
            spellController = World.Add(new SurvivorSpellController(player, playerHealth, voice, SurvivorSpells.All, SurvivorEvolutions.All));
            spawnDirector = World.Add(new SurvivorSpawnDirector(this, player, SurvivorEnemies.All, SurvivorEnemies.Summoned));
            try
            {
                upgradeController = new SurvivorUpgradeController(
                    SurvivorUpgrades.All,
                    spellController.BaseSpellDefinitions.Select(SurvivorSpellLevelUpgradeEffect.CreateDefinition)
                        .Concat(spellController.Evolutions.Select(SurvivorEvolutionUpgradeEffect.CreateDefinition)),
                    World.Random);
            }
            catch (ArgumentException exception)
            {
                HubServices.Log.Failure(exception.Message);
                Processing = false;
                return;
            }

            SelectStage(stage);
            playerHealth.Depleted += OnPlayerDepleted;
            playerHealth.Changed += OnPlayerHealthChanged;
            spellController.SetUpgradeChoices(SurvivorUpgrades.All);
            spellController.ChoiceVoiceRecognized += OnChoiceVoiceRecognized;
            spellController.CastDenied += OnCastDenied;
            spellController.SpellChanged += OnSpellChanged;
            HubServices.UFeel.SpeechLanguageChanged += OnLanguageChanged;
        }

        public override void Tick(float deltaTime)
        {
            if (IsSpellPreview)
            {
                TickSpellPreview(deltaTime);
                return;
            }

            if (!gameEntered)
                EnterGame();

            float unscaledDelta = World.UnscaledDeltaTime;
            if (IsBenchmark)
                TickBenchmark();
            else if (isSimulation)
                TickSimulation(deltaTime);

            perfOverlay!.Tick(unscaledDelta);
            voiceOverlay!.Tick(unscaledDelta);
            UpdateTimeScale(unscaledDelta);
            hud!.SetGaze(player.GazePoint, IsPlaying && activeScreen == null && !player.IsMouseControl, unscaledDelta);
            hud.SetGazeGrid(debugGazeGrid && IsPlaying, player.GazeCell.Column, player.GazeCell.Row);
            hud.Tick(unscaledDelta);
            TickMusic(unscaledDelta);

            if (activeScreen != null)
            {
                if (activeScreen is not ISurvivorDebugScreen && activeScreen != resultsScreen && !IsRunInProgress && TryOpenDebugMenu())
                    return;

                if (activeScreen is ISurvivorUpgradeScreen && HubServices.Keys.LetterDown('r') && TryShuffle())
                    return;

                if (TrySwapRunMenu())
                    return;

                int? selection = activeScreen.Tick(unscaledDelta);
                if (selection.HasValue)
                    screenSelected!(selection.Value);

                return;
            }

            if (!IsPlaying)
                return;

            if (TryOpenDebugMenu())
                return;

            if (UiFocus.IsFree && (MenuKeys.Pause() || MenuKeys.PauseGesture()))
            {
                PauseGame();
                return;
            }

            score.Tick(deltaTime);
            combo.Tick(deltaTime);
            playerDamageCooldown = Math.Max(0f, playerDamageCooldown - deltaTime);
            ProcessDeaths();
            UpdateWaveEvent();
            bool timeUp = stage.Boss == null && !stage.Endless && score.SurvivalTime >= stage.DurationSeconds;
            if ((timeUp || UpdateBoss(deltaTime)) && !IsBenchmark)
            {
                EndRun(victory: true);
                return;
            }

            RefreshHud();
            TickHeartbeat(deltaTime);
        }

        public void OnFocusLost()
        {
            if (state == SurvivorGameState.Playing && activeScreen == null)
                PauseGame();
        }

        private void OnPlayerHealthChanged(int change) => World.Texts.Health(player.Position, change);

        public void DamagePlayer(int amount, Vector2 sourcePosition)
        {
            if (!IsPlaying || playerDamageCooldown > 0f || player.Buffs.IsInvulnerable || debugGodMode || previewScene?.PlayerTakesHits == false)
                return;

            playerDamageCooldown = PlayerDamageCooldown;
            player.Shake(PlayerHurtShake);
            World.Sounds.Play(SurvivorSound.PlayerHurt);
            bool shielded = player.Buffs.Shield > 0;
            int unabsorbedDamage = player.Buffs.AbsorbDamage(amount);
            if (shielded && player.Buffs.Shield == 0)
                World.Sounds.Play(SurvivorSound.ShieldBreak);

            if (unabsorbedDamage == 0)
                return;

            player.ApplyHitKnockback(player.Position - sourcePosition);
            if (!IsSpellPreview)
                playerHealth.TakeDamage(unabsorbedDamage);
            else if (playerHealth.CurrentHealth > 1)
                playerHealth.TakeDamage(1);
        }

        public void AnnounceEnemy(SurvivorEnemyDefinition definition)
        {
            RecordEncounter(definition, 0);
            if (!seenEnemies.Add(definition.DisplayName) || score.SurvivalTime < AnnounceAfterSeconds || hud == null)
                return;

            hud.ShowBanner(definition.DisplayNameFor(HubServices.UFeel.SpeechLanguage).ToUpperInvariant(), UiPalette.Danger);
        }

        public IEnumerable<Vector2> RecentDeathsNear(Vector2 center, float radius, float maxAge)
        {
            float since = score.SurvivalTime - maxAge;
            foreach ((Vector2 position, float time) in recentDeaths)
            {
                if (time >= since && position.DistanceSquaredTo(center) <= radius * radius)
                    yield return position;
            }
        }

        public void AnnounceBossPhase(SurvivorBossBase phasedBoss)
        {
            string name = BossName(phasedBoss);
            hud?.ShowBanner($"{name} - PHASE {phasedBoss.Phase + 1}", UiPalette.Danger);
            player.Shake(BossPhaseShake);
        }

        public void AnnounceElite(SurvivorEnemyDefinition definition, SurvivorEliteModifier modifier)
        {
            RecordElite(modifier, 0);
            string name = definition.DisplayNameFor(HubServices.UFeel.SpeechLanguage);
            string text = SurvivorLocalization.Text($"Elite - {SurvivorElites.Name(modifier)} {name}", $"Élite - {name} {SurvivorElites.Name(modifier)}");
            hud?.ShowBanner(text.ToUpperInvariant(), SurvivorElites.Color(modifier));
        }

        public void EnqueueDeath(SurvivorEnemyDefinition? definition, SurvivorEliteModifier? elite, Vector2 position, int experience, SurvivorSound sound)
        {
            if (!IsRunInProgress)
                return;

            if (definition != null)
                RecordEncounter(definition, 1);

            if (elite is SurvivorEliteModifier modifier)
                RecordElite(modifier, 1);

            bool chest = elite != null;
            pendingDeaths.Enqueue((position, experience, sound, chest));
            recentDeaths.Enqueue((position, score.SurvivalTime));
            if (recentDeaths.Count > RecentDeathCapacity)
                recentDeaths.Dequeue();
        }

        public void CollectExperience(int amount)
        {
            if (!IsRunInProgress)
                return;

            int multiplier = waveEvent == SurvivorWaveEvent.DoubleExperience ? 2 : 1;
            pendingUpgrades += progression.AddExperience(Math.Max(1, SurvivorMath.RoundToInt(amount * multiplier * experienceMultiplier)));
            if (IsPlaying)
                OpenNextUpgrade();
        }

        protected override void OnRemoved()
        {
            playerHealth.Depleted -= OnPlayerDepleted;
            playerHealth.Changed -= OnPlayerHealthChanged;
            spellController.ChoiceVoiceRecognized -= OnChoiceVoiceRecognized;
            spellController.CastDenied -= OnCastDenied;
            spellController.SpellChanged -= OnSpellChanged;
            spellController.EndRun();
            HubServices.UFeel.SpeechLanguageChanged -= OnLanguageChanged;
            HubServices.Clock.TimeScale = 1f;
            music.Layered = false;
            activeScreen?.Close();
            UiSkin.Current = UiSkin.Default;
        }

        private static string BossName(SurvivorEnemyBase enemy)
        {
            return (enemy.Definition?.DisplayNameFor(HubServices.UFeel.SpeechLanguage) ?? "Boss").ToUpperInvariant();
        }

        private static string SettingsText()
        {
            return SurvivorLocalization.Text("Settings", "Paramètres");
        }

        private static string ExitText()
        {
            return SurvivorLocalization.Text("Exit", "Quitter");
        }

        private static string RetryText()
        {
            return SurvivorLocalization.Text("Retry", "Recommencer");
        }

        private void SelectStage(SurvivorStageDefinition selected)
        {
            stage = selected;
            if (stage.Theme != null)
                arena.Theme = stage.Theme;

            Rgba accent = arena.Theme.Accent;
            UiSkin.Current = UiSkin.Survivor.WithAccent(new Rgba(MathF.Min(1f, accent.R * 1.2f), MathF.Min(1f, accent.G * 1.2f), MathF.Min(1f, accent.B * 1.2f)));
        }

        private SurvivorStageDefinition? StageFromArguments()
        {
            string? id = launch.Value(StageArgument);
            if (id == null)
                return null;

            SurvivorStageDefinition? found = SurvivorStages.All.FirstOrDefault(candidate => candidate.Id == id);
            if (found == null)
                HubServices.Log.Warning($"No Survivor stage has the id '{id}'.");

            return found;
        }

        private bool UpdateBoss(float deltaTime)
        {
            if (IsBossFight)
            {
                hud!.SetBoss(BossName(boss!), boss!.HealthRatio);
                return false;
            }

            if (boss != null || bossDefeated)
            {
                if (boss != null)
                {
                    boss = null;
                    bossesDefeated++;
                    bossDefeated = true;
                    bossWarned = false;
                    hud!.SetBoss(null, 0f);
                    music.BossActive = false;
                }

                if (!stage.Endless)
                {
                    bossDefeatedTime += deltaTime;
                    return bossDefeatedTime >= BossVictoryDelay;
                }

                bossDefeated = false;
            }

            SurvivorEnemyDefinition? next = stage.BossAt(bossIndex);
            if (next == null)
                return false;

            float time = score.SurvivalTime;
            float bossTime = stage.BossTime(bossIndex);
            if (!bossWarned && time >= bossTime - BossWarningSeconds)
            {
                bossWarned = true;
                hud!.ShowBanner(SurvivorLocalization.Text("BOSS INCOMING", "BOSS EN APPROCHE"), UiPalette.Danger);
                World.Sounds.Play(SurvivorSound.WaveHorn);
            }

            if (time < bossTime)
                return false;

            bossIndex++;
            SpawnBoss(next);
            return false;
        }

        private void SpawnBoss(SurvivorEnemyDefinition definition)
        {
            boss = spawnDirector.SpawnBoss(definition) as SurvivorBossBase;
            if (boss == null)
                HubServices.Log.Failure($"Survivor stage '{stage.Id}' names a boss that is not a {nameof(SurvivorBossBase)}.");
            else
                music.BossActive = true;
        }

        private void TickMusic(float unscaledDelta)
        {
            float intensity = IsRunInProgress
                ? SurvivorMusic.Intensity(World.Enemies.Count, playerHealth.CurrentHealth == 1)
                : 0f;
            bool muffled = activeScreen is ISurvivorDebugScreen ? debugMuffle : state is SurvivorGameState.Paused or SurvivorGameState.UpgradeSelection;
            music.Tick(unscaledDelta, intensity, muffled);
        }

        private void TickHeartbeat(float deltaTime)
        {
            heartbeatTimer -= deltaTime;
            if (playerHealth.CurrentHealth != 1 || heartbeatTimer > 0f)
                return;

            heartbeatTimer = HeartbeatInterval;
            World.Sounds.Play(SurvivorSound.Heartbeat);
        }

        private void OnLanguageChanged()
        {
            hud?.RefreshLanguage();
            reopenScreen?.Invoke();
        }

        private void ProcessDeaths()
        {
            for (int i = 0; i < DeathsPerFrame && pendingDeaths.Count > 0; i++)
            {
                (Vector2 position, int experience, SurvivorSound sound, bool chest) = pendingDeaths.Dequeue();
                if (chest)
                {
                    elitesDefeated++;
                    SurvivorPickup.Spawn(World, position, SurvivorPickupKind.Chest);
                }

                SurvivorBurst.Spawn(World, position, DeathBurstRadius, DeathBurstColor);
                World.Sounds.PlayAt(sound, position);
                RegisterKillRewards(position, experience);
                score.RegisterEnemyDefeated(combo.ScoreMultiplier);
                World.Orbs.Spawn(position, experience);
            }

            SurvivorPerfCounters.QueuedDeaths = pendingDeaths.Count;
        }

        private void EnterGame()
        {
            gameEntered = true;
            hud = ui.Hud(this, playerHealth.MaxHealth, spellController.SpellDefinitions, spellController.HudName, spell => spellController.IsEvolution(spell.Id));
            perfOverlay = ui.PerfOverlay(this);
            voiceOverlay = ui.VoiceOverlay(spellController.Voice);
            if (launch.Has(SimulationArgument))
            {
                StartSimulation();
                return;
            }

            if (launch.Seconds(BenchmarkArgument, DefaultBenchmarkSeconds) is float seconds)
            {
                StartBenchmark(seconds);
                return;
            }

            if (launch.Value(PreviewArgument) is string preview)
            {
                StartPreview(preview);
                return;
            }

            OpenMainMenu();
        }

        private void UpdateTimeScale(float unscaledDelta)
        {
            slowMotionRemaining = Math.Max(0f, slowMotionRemaining - unscaledDelta);
            if (!UiFocus.IsFree)
                return;

            float timeScale = (slowMotionRemaining > 0f ? SlowMotionScale : 1f) * debugSpeed;
            if (state is SurvivorGameState.Paused or SurvivorGameState.UpgradeSelection)
                timeScale = 0f;

            HubServices.Clock.TimeScale = timeScale;
        }

        private void RefreshHud()
        {
            ISurvivorHud activeHud = hud!;
            activeHud.SetStats(score.SurvivalTime, score.Score, playerHealth.CurrentHealth, playerHealth.MaxHealth);
            activeHud.SetProgression(progression.Level, progression.Experience, progression.ExperienceToNextLevel);
            activeHud.SetWave(score.SurvivalTime, waveEvent);
            activeHud.SetCombo(combo.Count);
            activeHud.SetControlMode(player.IsMouseControl);
            activeHud.SetVoiceInput(spellController.IsVoiceInputEnabled);
            hudTargetTimer -= World.UnscaledDeltaTime;
            if (hudTargetTimer <= 0f || hudTarget is not { IsAlive: true, RegistryIndex: >= 0 })
            {
                hudTargetTimer = HudTargetInterval;
                hudTarget = World.Enemies.FindNearestEnemy(player.Position, float.PositiveInfinity);
            }

            activeHud.SetTarget(hudTarget);
            foreach (SurvivorSpellDefinition spell in spellController.SpellDefinitions)
            {
                activeHud.SetSpellCooldown(
                    spell.Id,
                    spellController.CooldownRemaining(spell.Id),
                    spellController.CooldownDuration(spell.Id));
            }
        }

        private async void StartGame()
        {
            BeginRunState();
            System.Threading.Tasks.Task<bool> starting = spellController.BeginRunAsync();
            ApplyMeta();
            bool spellInputReady = await starting;
            if (!IsActive || !IsPlaying || spellInputReady)
                return;

            spellController.EndRun();
            ClearRunEntities();
            state = SurvivorGameState.Menu;
            music.Layered = false;
            hud!.SetVisible(false);
            OpenRunMenu(() => (SurvivorLocalization.Text("Voice unavailable", "Voix indisponible"), RetryText(), string.Empty));
        }

        private void BeginRunState()
        {
            ResetMetaRun();
            runEnemies.Clear();
            runElites.Clear();
            boss = null;
            bossWarned = false;
            bossDefeated = false;
            bossIndex = 0;
            bossDefeatedTime = 0f;
            music.BossActive = false;
            music.Play(stage.Music);
            hud!.SetBoss(null, 0f);
            pendingUpgrades = 0;
            pendingChests = 0;
            playerDamageCooldown = 0f;
            ResetRewards();
            Stats.Reset();
            SpellStats.Reset();
            progression.Reset();
            upgradeController.Reset();
            ClearRunEntities();
            score.BeginRun();
            playerHealth.Reset();
            arena.Reseed(World.EffectsRandom.Range(0, 1 << 30));
            player.ResetForRun(Vector2.Zero);
            state = SurvivorGameState.Playing;
            hud.SetVisible(true);
            hud.ShowBanner(stage.DisplayNameFor(HubServices.UFeel.SpeechLanguage).ToUpperInvariant(), UiPalette.Accent);
            HubServices.Sounds.Play(SoundCue.Start);
        }

        private void OnPlayerDepleted()
        {
            if (IsPlaying && !TryUseSecondChance())
                EndRun(victory: false);
        }

        private void PauseGame()
        {
            state = SurvivorGameState.Paused;
            hud!.SetTarget(null);
            OpenPauseMenu();
        }

        private void OpenPauseMenu(int selected = 0)
        {
            MenuEntry[] actions =
            {
                new(SurvivorLocalization.Text("Resume", "Reprendre")),
                new("Stats"),
                new(SettingsText()),
                new("Menu"),
            };
            ISurvivorMenuScreen menu = ui.Menu("Pause", actions, 0, selected: selected);
            OpenScreen(menu, selection =>
            {
                switch (selection)
                {
                    case 0:
                        CloseScreen();
                        state = SurvivorGameState.Playing;
                        break;
                    case 1:
                        OpenScreen(ui.Stats(CreateStatsSnapshot()), _ => OpenPauseMenu(1));
                        break;
                    case 2:
                        OpenScreen(ui.Settings(), _ => OpenPauseMenu(2));
                        break;
                    case 3:
                        CloseScreen();
                        AbandonRun();
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(selection));
                }
            });
            reopenScreen = () => OpenPauseMenu(menu.Selected);
        }

        private void ExitGame()
        {
            spellController.EndRun();
            state = SurvivorGameState.Menu;
            HubServices.Clock.TimeScale = 1f;
            GameFlow.Quit();
        }

        private void LeaveToHub()
        {
            spellController.EndRun();
            state = SurvivorGameState.Menu;
            HubServices.Clock.TimeScale = 1f;
            GameFlow.ReturnToHub();
        }

        private void OpenScreen(ISurvivorScreen screen, Action<int> onSelected)
        {
            activeScreen?.Close();
            activeScreen = screen;
            screenSelected = onSelected;
            reopenScreen = null;
            ui.ShowCursor(true);
        }

        private void CloseScreen()
        {
            activeScreen?.Close();
            activeScreen = null;
            screenSelected = null;
            reopenScreen = null;
            ui.ShowCursor(player.IsMouseControl);
        }

        private void OpenNextUpgrade()
        {
            if (pendingChests > 0 || pendingUpgrades > 0)
            {
                bool chest = pendingChests > 0;
                currentUpgradeChoices = chest
                    ? upgradeController.CreateChoices(CreateUpgradeContext(), UpgradeChoiceCount, definition => definition.Effect is SurvivorSpellLevelUpgradeEffect)
                    : upgradeController.CreateChoices(CreateUpgradeContext(), UpgradeChoiceCount);
                if (chest && currentUpgradeChoices.Count == 0)
                    currentUpgradeChoices = upgradeController.CreateChoices(CreateUpgradeContext(), UpgradeChoiceCount);

                if (currentUpgradeChoices.Count > 0)
                {
                    if (chest)
                        pendingChests--;
                    else
                        pendingUpgrades--;

                    hud!.SetTarget(null);
                    state = SurvivorGameState.UpgradeSelection;
                    List<SurvivorUpgradeCard> cards = currentUpgradeChoices.Select(CreateUpgradeCard).ToList();
                    spellController.ResetVoice();
                    OpenScreen(
                        ui.Upgrade(cards, progression.Level, spellController.ChoosePrompt, CreateStatsSnapshot(), ShufflePrompt()),
                        CompleteUpgrade);
                    return;
                }
            }

            pendingUpgrades = 0;
            pendingChests = 0;
            spellController.ResetVoice();
            if (state == SurvivorGameState.UpgradeSelection)
            {
                CloseScreen();
                state = SurvivorGameState.Playing;
                LevelUpBurst();
            }
        }

        private void OnSpellChanged(SurvivorSpellDefinition definition)
        {
            hud?.SetSpellLevel(definition.Id, spellController.SpellLevel(definition.Id));
        }

        private void OnChoiceVoiceRecognized(IReadOnlyList<string> commandIds)
        {
            if (activeScreen is not ISurvivorUpgradeScreen upgradeScreen)
                return;

            if (commandIds.Contains(SurvivorSpellController.ShuffleVoiceId) && TryShuffle())
                return;

            if (upgradeScreen.HandleVoice(commandIds, SurvivorSpellController.ChooseVoiceId) is int selectedIndex)
                CompleteUpgrade(selectedIndex);
        }

        private void OnCastDenied(SurvivorSpellDefinition definition)
        {
            hud?.FlashSpell(definition.Id);
        }

        private SurvivorUpgradeCard CreateUpgradeCard(SurvivorUpgradeDefinition definition)
        {
            string? spellId = definition.Effect?.SpellId;
            if (spellId == null)
            {
                string name = SpeechNormalizer.Normalize(definition.DisplayNameFor(HubServices.UFeel.SpeechLanguage));
                return new SurvivorUpgradeCard(definition, SurvivorSpellController.UpgradeVoiceId(definition.Id), new[] { name }, 0);
            }

            int level = definition.Effect is SurvivorSpellLevelUpgradeEffect ? spellController.SpellLevel(spellId) : 0;
            return new SurvivorUpgradeCard(definition, spellId, spellController.SpokenPhrases(spellId), level);
        }

        private void CompleteUpgrade(int choiceIndex)
        {
            if ((uint)choiceIndex >= (uint)currentUpgradeChoices.Count)
                throw new ArgumentOutOfRangeException(nameof(choiceIndex));

            upgradeController.Apply(currentUpgradeChoices[choiceIndex], CreateUpgradeContext());
            currentUpgradeChoices = Array.Empty<SurvivorUpgradeDefinition>();
            OpenNextUpgrade();
        }

        private SurvivorUpgradeContext CreateUpgradeContext()
        {
            return new SurvivorUpgradeContext(Stats, playerHealth, spellController, score);
        }

        private void ClearRunEntities()
        {
            World.Clear(entity => entity.IsRunEntity);
            World.Texts.Clear();
            World.Bursts.Clear();
            World.EnemyProjectiles.Clear();
            World.Telegraphs.Clear();
            World.Hazards.Clear();
            World.Orbs.Clear();
            seenEnemies.Clear();
            recentDeaths.Clear();
            pendingDeaths.Clear();
        }

        private SurvivorStatsSnapshot CreateStatsSnapshot()
        {
            List<(SurvivorStat, float)> stats = SurvivorRunStats.Stats.Select(stat => (stat, Stats.Bonus(stat))).ToList();
            List<SurvivorSpellLine> spells = new();
            foreach (SurvivorSpellDefinition spell in spellController.SpellDefinitions)
            {
                int level = spellController.SpellLevel(spell.Id);
                if (level == 0)
                    continue;

                SurvivorSpellStats.Entry? entry = SpellStats.For(spell.Id);
                spells.Add(new SurvivorSpellLine(
                    spell.Id,
                    spell.DisplayNameFor(HubServices.UFeel.SpeechLanguage),
                    spell.IconColor,
                    level,
                    spellController.IsEvolution(spell.Id),
                    entry?.Damage ?? 0,
                    entry?.Kills ?? 0,
                    entry?.Casts ?? 0));
            }

            spells.Sort((first, second) => second.Damage != first.Damage ? second.Damage.CompareTo(first.Damage) : second.Casts.CompareTo(first.Casts));
            return new SurvivorStatsSnapshot(
                playerHealth.CurrentHealth,
                playerHealth.MaxHealth,
                progression.Level,
                score.EnemiesDefeated,
                SurvivorMath.FloorToInt(score.SurvivalTime),
                score.Score,
                stats,
                spells);
        }
    }
}

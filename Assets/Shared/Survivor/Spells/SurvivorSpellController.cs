using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using GameHub.Common;
using GameHub.Platform;
using GameHub.Speech;
using UFeel;

namespace GameHub.Survivor
{
    public sealed class SurvivorSpellController : SurvivorEntity
    {
        public const int MaximumSpellLevel = 5;
        public const float MinimumBaseCooldown = 1.5f;
        public const float MinimumCooldown = 1f;
        public const string ChooseVoiceId = "@choose";
        public const string ShuffleVoiceId = "@shuffle";

        private const string UpgradeVoicePrefix = "@upgrade:";

        private const float DeniedDarkening = 0.5f;
        private const float EchoVolume = 0.7f;
        private const float EchoPitch = 1.15f;
        private const float DangerRadius = 90f;

        private static readonly Vector2 EchoShoutOffset = new(0f, -36f);

        private readonly List<SpellRuntime> spells = new();
        private readonly Dictionary<string, SpellRuntime> spellsById = new(StringComparer.OrdinalIgnoreCase);
        private readonly List<SurvivorSpellDefinition> configuredDefinitions = new();
        private readonly List<string> choiceIds = new();
        private readonly Dictionary<string, SurvivorEvolutionDefinition> evolutionsByEvolved = new(StringComparer.OrdinalIgnoreCase);
        private SurvivorUpgradeDefinition[] upgradeChoices = Array.Empty<SurvivorUpgradeDefinition>();
        private SurvivorGameManager manager = null!;
        private float pendingHealing;
        private int runGeneration;
        private string chooseCommand = string.Empty;
        private bool isConfigured;
        private bool isActive;
        private SpellRuntime? lastCast;

        public SurvivorSpellController(
            SurvivorPlayerController player,
            SurvivorHealth playerHealth,
            SurvivorSpeechCommandAdapter speechAdapter,
            IReadOnlyList<SurvivorSpellDefinition> availableSpells,
            IReadOnlyList<SurvivorEvolutionDefinition> availableEvolutions)
        {
            Player = player;
            PlayerHealth = playerHealth;
            SpeechAdapter = speechAdapter;
            AvailableSpells = availableSpells;
            AvailableEvolutions = availableEvolutions;
        }

        public SurvivorPlayerController Player { get; }

        public SurvivorHealth PlayerHealth { get; }

        public SurvivorSpeechCommandAdapter SpeechAdapter { get; }

        public IReadOnlyList<SurvivorSpellDefinition> AvailableSpells { get; }

        public IReadOnlyList<SurvivorEvolutionDefinition> AvailableEvolutions { get; }

        public IReadOnlyList<SurvivorSpellDefinition> SpellDefinitions => configuredDefinitions;

        public IEnumerable<SurvivorSpellDefinition> BaseSpellDefinitions => configuredDefinitions.Where(definition => !IsEvolution(definition.Id));

        public IEnumerable<SurvivorEvolutionDefinition> Evolutions => evolutionsByEvolved.Values;

        public bool IsVoiceInputEnabled => SpeechAdapter.IsVoiceInputEnabled;

        public SurvivorSpeechCommandAdapter Voice => SpeechAdapter;

        public bool AutoCast { get; set; }

        public bool CanCastNow => isActive && manager.IsPlaying;

        public bool SimulateVoiceCast(Vector2 casterPosition)
        {
            SpellRuntime? best = null;
            bool inDanger = World.Enemies.FindNearestEnemy(casterPosition, DangerRadius) != null;
            foreach (SpellRuntime spell in spells)
            {
                if (spell.Level == 0 || spell.CooldownRemaining > 0f || spell.Definition.Effect is SurvivorEchoSpellEffect ||
                    (spell.Definition.Role == SurvivorSpellRole.Mobility && !inDanger))
                {
                    continue;
                }

                if (best == null || spell.IsEvolution || (!best.IsEvolution && spell.Definition.CooldownSeconds > best.Definition.CooldownSeconds))
                    best = spell;
            }

            if (best == null)
                return false;

            OnVoiceAction(best.Definition.Id);
            return true;
        }

        public string ChoosePrompt => $"\"{CultureInfo.InvariantCulture.TextInfo.ToTitleCase(chooseCommand)}\"";

        public event Action<SurvivorSpellDefinition>? SpellChanged;

        public event Action<SurvivorSpellDefinition>? CastDenied;

        public event Action<IReadOnlyList<string>>? ChoiceVoiceRecognized;

        protected override void OnAdded()
        {
            manager = World.Game;
            if (!TryConfigureSpells())
            {
                Processing = false;
                return;
            }

            SpeechAdapter.ActionRecognized += OnVoiceAction;
            SpeechAdapter.Decided += OnVoiceDecided;
            HubServices.UFeel.SpeechLanguageChanged += OnSpeechLanguageChanged;
        }

        public override void Tick(float delta)
        {
            if (!isActive)
                return;

            float cooldownDelta = delta * Player.Buffs.CooldownRateMultiplier;
            foreach (SpellRuntime spell in spells)
            {
                spell.Tick(cooldownDelta);
                if (spell.Buffered && spell.CooldownRemaining <= 0f && manager.IsPlaying)
                {
                    spell.Buffered = false;
                    Cast(spell);
                }
            }

            if (AutoCast && manager.IsPlaying)
                CastReadySpells();
        }

        protected override void OnRemoved()
        {
            SpeechAdapter.ActionRecognized -= OnVoiceAction;
            SpeechAdapter.Decided -= OnVoiceDecided;

            HubServices.UFeel.SpeechLanguageChanged -= OnSpeechLanguageChanged;
        }

        public async Task<bool> BeginRunAsync(bool listen = true)
        {
            if (!isConfigured)
                return false;

            int generation = ++runGeneration;
            pendingHealing = 0f;
            lastCast = null;
            foreach (SpellRuntime spell in spells)
            {
                spell.Reset();
                SpellChanged?.Invoke(spell.Definition);
            }

            if (!listen)
            {
                chooseCommand = ChooseCommand(HubServices.UFeel.SpeechLanguage);
                isActive = true;
                return true;
            }

            SpeechLanguage selectedLanguage = HubServices.UFeel.SpeechLanguage;
            bool listeningStarted = await SpeechAdapter.StartListeningAsync(BuildVocabulary(selectedLanguage));
            if (generation != runGeneration)
                return false;

            if (selectedLanguage != HubServices.UFeel.SpeechLanguage)
                SpeechAdapter.UpdateVocabulary(BuildVocabulary(HubServices.UFeel.SpeechLanguage));

            RefreshCombos();

            isActive = listeningStarted;
            return listeningStarted;
        }

        public void EndRun()
        {
            runGeneration++;
            isActive = false;
            chooseCommand = string.Empty;
            SpeechAdapter.StopListening();
            foreach (SpellRuntime spell in spells)
                spell.Buffered = false;
        }

        public IReadOnlyList<string> SpokenPhrases(string spellId)
        {
            if (evolutionsByEvolved.TryGetValue(spellId, out SurvivorEvolutionDefinition? evolution))
                return new[] { $"{SpokenPhrases(evolution.FirstSpell!.Id)[0]} + {SpokenPhrases(evolution.SecondSpell!.Id)[0]}" };

            return NormalizedPhrases(Find(spellId).Definition, HubServices.UFeel.SpeechLanguage);
        }

        public bool IsEvolution(string spellId) => evolutionsByEvolved.ContainsKey(spellId);

        public SurvivorSpellDefinition Definition(string spellId) => Find(spellId).Definition;

        public string HudName(SurvivorSpellDefinition definition)
        {
            SpeechLanguage language = HubServices.UFeel.SpeechLanguage;
            return evolutionsByEvolved.TryGetValue(definition.Id, out SurvivorEvolutionDefinition? evolution)
                ? $"{evolution.FirstSpell!.DisplayNameFor(language)} + {evolution.SecondSpell!.DisplayNameFor(language)}"
                : definition.DisplayNameFor(language);
        }

        public bool CanEvolve(string evolvedId)
        {
            return evolutionsByEvolved.TryGetValue(evolvedId, out SurvivorEvolutionDefinition? evolution) &&
                   Find(evolvedId).Level == 0 &&
                   Find(evolution.FirstSpell!.Id).Level >= MaximumSpellLevel &&
                   Find(evolution.SecondSpell!.Id).Level >= MaximumSpellLevel;
        }

        public void UnlockAllEvolutions()
        {
            foreach (string evolvedId in evolutionsByEvolved.Keys)
            {
                if (Find(evolvedId).Level == 0)
                    UnlockSpell(evolvedId);
            }
        }

        public static string UpgradeVoiceId(string upgradeId)
        {
            return UpgradeVoicePrefix + upgradeId;
        }

        public void SetUpgradeChoices(IEnumerable<SurvivorUpgradeDefinition> upgrades)
        {
            upgradeChoices = upgrades.Where(upgrade => upgrade.Effect?.SpellId == null).ToArray();
        }

        public void ResetVoice()
        {
            foreach (SpellRuntime spell in spells)
                spell.Buffered = false;

            if (isActive)
                SpeechAdapter.ResetListener();
        }

        public float CooldownRemaining(string spellId)
        {
            return Find(spellId).CooldownRemaining;
        }

        public float CooldownDuration(string spellId)
        {
            SpellRuntime spell = Find(spellId);
            float duration = spell.Definition.CooldownSeconds * manager.Stats.CooldownMultiplier * SurvivorSpellLevels.Cooldown(spell.Level);
            return Math.Max(MinimumCooldown, duration);
        }

        public int SpellLevel(string spellId)
        {
            return Find(spellId).Level;
        }

        public bool CanUnlockSpell(string spellId)
        {
            return spellsById.TryGetValue(spellId, out SpellRuntime? spell) && spell.Level == 0;
        }

        public void UnlockSpell(string spellId)
        {
            SpellRuntime spell = Find(spellId);
            if (spell.Level > 0)
                throw new InvalidOperationException($"Survivor spell '{spellId}' is already unlocked.");

            spell.Level = 1;
            if (spell.IsEvolution)
                RefreshCombos();

            SpellChanged?.Invoke(spell.Definition);
        }

        public bool CanLevelUpSpell(string spellId)
        {
            return spellsById.TryGetValue(spellId, out SpellRuntime? spell) &&
                   !spell.IsEvolution && spell.Level > 0 && spell.Level < MaximumSpellLevel;
        }

        public void LevelUpSpell(string spellId)
        {
            if (!CanLevelUpSpell(spellId))
                throw new InvalidOperationException($"Survivor spell '{spellId}' cannot level up.");

            SpellRuntime spell = Find(spellId);
            spell.Level++;
            SpellChanged?.Invoke(spell.Definition);
        }

        public void SetSpellLevel(string spellId, int level)
        {
            SpellRuntime spell = Find(spellId);
            int next = Math.Clamp(level, 0, spell.IsEvolution ? 1 : MaximumSpellLevel);
            if (next == spell.Level)
                return;

            spell.Level = next;
            if (spell.IsEvolution)
                RefreshCombos();

            SpellChanged?.Invoke(spell.Definition);
        }

        public void UnlockAllSpells()
        {
            foreach (SpellRuntime spell in spells)
            {
                if (spell.Level == 0 && !spell.IsEvolution)
                    UnlockSpell(spell.Definition.Id);
            }
        }

        public void MaximizeSpellLevels()
        {
            foreach (SpellRuntime spell in spells)
            {
                while (CanLevelUpSpell(spell.Definition.Id))
                    LevelUpSpell(spell.Definition.Id);
            }
        }

        public void CastForPreview(string spellId) => Cast(Find(spellId));

        public void ResetCooldowns()
        {
            foreach (SpellRuntime spell in spells)
                spell.StartCooldown(0f);
        }

        internal void HealPlayer(float amount)
        {
            pendingHealing += amount;
            int wholeHealing = SurvivorMath.FloorToInt(pendingHealing);
            if (wholeHealing <= 0)
                return;

            pendingHealing -= wholeHealing;
            PlayerHealth.Heal(wholeHealing);
        }

        internal bool EchoLastSpell(float damageMultiplier)
        {
            if (lastCast == null)
                return false;

            SurvivorSpellContext context = CreateContext(lastCast, damageMultiplier);
            if (!lastCast.Definition.Effect!.Cast(context))
                return false;

            World.Sounds.Play(lastCast.CastSound, EchoVolume, EchoPitch);
            string shout = lastCast.Definition.DisplayNameFor(HubServices.UFeel.SpeechLanguage).ToUpperInvariant();
            World.Texts.Shout(Player.Position + EchoShoutOffset, shout, lastCast.Definition.IconColor);
            return true;
        }

        private void CastReadySpells()
        {
            foreach (SpellRuntime spell in spells)
            {
                if (spell.Level > 0 && spell.CooldownRemaining <= 0f && spell.Definition.Effect is not SurvivorEchoSpellEffect &&
                    spell.Definition.Role != SurvivorSpellRole.Mobility)
                {
                    Cast(spell);
                }
            }
        }

        private SpellRuntime Find(string spellId)
        {
            return spellsById.TryGetValue(spellId, out SpellRuntime? spell)
                ? spell
                : throw new KeyNotFoundException($"No Survivor spell is configured with id '{spellId}'.");
        }

        private bool TryConfigureSpells()
        {
            if (AvailableSpells.Count == 0)
            {
                HubServices.Log.Failure("The Survivor needs at least one spell definition.");
                return false;
            }

            Dictionary<SpeechLanguage, HashSet<string>> phrasesByLanguage = new();
            foreach (SpeechLanguage language in (SpeechLanguage[])Enum.GetValues(typeof(SpeechLanguage)))
                phrasesByLanguage.Add(language, new HashSet<string>(StringComparer.Ordinal) { PhraseKey(ChooseCommand(language)), PhraseKey(ShuffleCommand(language)) });

            foreach (SurvivorSpellDefinition? definition in AvailableSpells)
            {
                if (!TryRegister(definition, phrasesByLanguage))
                    return false;
            }

            foreach (SurvivorEvolutionDefinition? evolution in AvailableEvolutions)
            {
                if (evolution?.FirstSpell == null || evolution.SecondSpell == null || evolution.Evolved == null ||
                    !spellsById.ContainsKey(evolution.FirstSpell.Id) || !spellsById.ContainsKey(evolution.SecondSpell.Id) ||
                    evolution.FirstSpell == evolution.SecondSpell)
                {
                    HubServices.Log.Failure("A Survivor evolution needs two different base spells from the spell catalog and an evolved spell.");
                    return false;
                }

                if (!TryRegister(evolution.Evolved, null))
                    return false;

                evolutionsByEvolved.Add(evolution.Evolved.Id, evolution);
            }

            isConfigured = true;
            return true;
        }

        private bool TryRegister(SurvivorSpellDefinition? definition, Dictionary<SpeechLanguage, HashSet<string>>? phrasesByLanguage)
        {
            if (definition == null ||
                string.IsNullOrWhiteSpace(definition.DisplayName) ||
                definition.Effect == null ||
                !(definition.CooldownSeconds >= MinimumBaseCooldown) || !float.IsFinite(definition.CooldownSeconds))
            {
                HubServices.Log.Failure($"{nameof(SurvivorSpellController)} contains an incomplete spell definition.");
                return false;
            }

            if (!SurvivorValidation.IsValidId(definition.Id))
            {
                HubServices.Log.Failure($"Survivor spell id '{definition.Id}' may only contain letters, numbers, underscores, and hyphens.");
                return false;
            }

            if (spellsById.ContainsKey(definition.Id))
            {
                HubServices.Log.Failure($"Duplicate Survivor spell id '{definition.Id}'.");
                return false;
            }

            string? effectError = definition.Effect.ValidationError();
            if (effectError != null)
            {
                HubServices.Log.Failure($"Survivor spell '{definition.Id}' has an invalid effect: {effectError}.");
                return false;
            }

            foreach ((SpeechLanguage language, HashSet<string> phrases) in phrasesByLanguage ?? new Dictionary<SpeechLanguage, HashSet<string>>())
            {
                IReadOnlyList<string> sourcePhrases = definition.PhrasesFor(language);
                if (sourcePhrases.Count == 0 || sourcePhrases.Any(phrase => PhraseKey(phrase).Length == 0))
                {
                    HubServices.Log.Failure($"Survivor spell '{definition.Id}' needs valid {language} speech phrases.");
                    return false;
                }

                foreach (string phrase in NormalizedPhrases(definition, language))
                {
                    if (!phrases.Add(PhraseKey(phrase)))
                    {
                        HubServices.Log.Failure($"Survivor speech phrase '{phrase}' is assigned more than once for {language}.");
                        return false;
                    }
                }
            }

            if (!Enum.TryParse(definition.CastCue, out SurvivorSound castSound) ||
                (definition.ImpactCue.Length > 0 && !Enum.TryParse(definition.ImpactCue, out SurvivorSound _)))
            {
                HubServices.Log.Failure($"Survivor spell '{definition.Id}' names an unknown cast or impact cue.");
                return false;
            }

            SpellRuntime spell = new(definition, phrasesByLanguage == null)
            {
                CastSound = castSound,
                ImpactSound = definition.ImpactCue.Length > 0 ? Enum.Parse<SurvivorSound>(definition.ImpactCue) : null,
            };
            spells.Add(spell);
            spellsById.Add(definition.Id, spell);
            configuredDefinitions.Add(definition);
            return true;
        }

        private void RefreshCombos()
        {
            List<VoiceCombo> combos = new();
            foreach ((string evolvedId, SurvivorEvolutionDefinition evolution) in evolutionsByEvolved)
            {
                if (Find(evolvedId).Level == 0)
                    continue;

                SurvivorSpellDefinition first = evolution.FirstSpell!;
                SurvivorSpellDefinition second = evolution.SecondSpell!;
                combos.Add(first.CooldownSeconds >= second.CooldownSeconds
                    ? new VoiceCombo(evolvedId, first.Id, second.Id)
                    : new VoiceCombo(evolvedId, second.Id, first.Id));
            }

            SpeechAdapter.SetCombos(combos);
        }

        private static string PhraseKey(string phrase)
        {
            return string.Join(" ", VoiceWords.Significant(phrase));
        }

        private VoiceVocabulary BuildVocabulary(SpeechLanguage language)
        {
            chooseCommand = ChooseCommand(language);
            List<VoicePhrase> phrases = new() { new VoicePhrase(ChooseVoiceId, chooseCommand), new VoicePhrase(ShuffleVoiceId, ShuffleCommand(language)) };
            foreach (SpellRuntime spell in spells)
            {
                foreach (string phrase in NormalizedPhrases(spell.Definition, language))
                    phrases.Add(new VoicePhrase(spell.Definition.Id, phrase));
            }

            foreach (SurvivorUpgradeDefinition upgrade in upgradeChoices)
            {
                string name = upgrade.DisplayNameFor(language);
                if (PhraseKey(name).Length > 0)
                    phrases.Add(new VoicePhrase(UpgradeVoiceId(upgrade.Id), name));
            }

            return new VoiceVocabulary(phrases, VoiceFillers.For(language));
        }

        private static string[] NormalizedPhrases(SurvivorSpellDefinition definition, SpeechLanguage language)
        {
            return definition.PhrasesFor(language)
                .Select(phrase => phrase.Trim().ToLowerInvariant())
                .Distinct(StringComparer.Ordinal)
                .ToArray();
        }

        private void OnVoiceAction(string commandId)
        {
            if (!isActive || !manager.IsPlaying ||
                !spellsById.TryGetValue(commandId, out SpellRuntime? spell) || spell.Level == 0)
            {
                return;
            }

            if (spell.CooldownRemaining <= 0f)
                Cast(spell);
            else if (spell.CooldownRemaining <= SpeechAdapter.Tuning.CastBufferSeconds)
                spell.Buffered = true;
            else
                DenyCast(spell);
        }

        private void OnVoiceDecided(VoiceDecision decision)
        {
            if (!isActive || manager.IsPlaying || decision.Parse.Hits.Count == 0)
                return;

            choiceIds.Clear();
            foreach (VoiceHit hit in decision.Parse.Hits)
                choiceIds.Add(hit.CommandId);

            foreach ((string evolvedId, SurvivorEvolutionDefinition evolution) in evolutionsByEvolved)
            {
                if (choiceIds.Contains(evolution.FirstSpell!.Id) && choiceIds.Contains(evolution.SecondSpell!.Id))
                    choiceIds.Add(evolvedId);
            }

            ChoiceVoiceRecognized?.Invoke(choiceIds);
        }

        private void OnSpeechLanguageChanged()
        {
            if (isActive)
                SpeechAdapter.UpdateVocabulary(BuildVocabulary(HubServices.UFeel.SpeechLanguage));
        }

        public static string ShuffleCommand(SpeechLanguage language)
        {
            return language switch
            {
                SpeechLanguage.French => "mélanger",
                SpeechLanguage.German => "mischen",
                _ => "shuffle",
            };
        }

        private static string ChooseCommand(SpeechLanguage language)
        {
            return language switch
            {
                SpeechLanguage.English => "choose",
                SpeechLanguage.French => "choisir",
                SpeechLanguage.German => "wählen",
                _ => throw new ArgumentOutOfRangeException(nameof(language), language, null),
            };
        }

        private SurvivorSpellContext CreateContext(SpellRuntime spell, float damageMultiplier)
        {
            float levelBonus = spell.Level - 1;
            (float damage, float area, float effect) = SurvivorSpellLevels.PerLevel(spell.Definition.Role);
            return new SurvivorSpellContext(
                this,
                Player,
                manager.Stats,
                spell.Definition.Id,
                (1f + (damage * levelBonus)) * damageMultiplier,
                1f + (area * levelBonus),
                1f + (effect * levelBonus),
                spell.ImpactSound);
        }

        private void Cast(SpellRuntime spell)
        {
            SurvivorSpellContext context = CreateContext(spell, 1f);
            if (!spell.Definition.Effect!.Cast(context))
                return;

            if (spell.Definition.Effect is not SurvivorEchoSpellEffect)
                lastCast = spell;

            World.Sounds.Play(spell.CastSound);
            manager.SpellStats.RecordCast(spell.Definition.Id);
            string shout = spell.Definition.DisplayNameFor(HubServices.UFeel.SpeechLanguage).ToUpperInvariant() + "!";
            World.Texts.Shout(Player.Position, shout, spell.Definition.IconColor);
            spell.StartCooldown(CooldownDuration(spell.Definition.Id));
        }

        private void DenyCast(SpellRuntime spell)
        {
            World.Sounds.Denied();
            string name = spell.Definition.DisplayNameFor(HubServices.UFeel.SpeechLanguage).ToUpperInvariant();
            string label = string.Format(CultureInfo.InvariantCulture, "{0} {1:0.0}s", name, spell.CooldownRemaining);
            World.Texts.Shout(Player.Position, label, spell.Definition.IconColor.Darkened(DeniedDarkening));
            CastDenied?.Invoke(spell.Definition);
        }

        private sealed class SpellRuntime
        {
            public SpellRuntime(SurvivorSpellDefinition definition, bool isEvolution)
            {
                Definition = definition;
                IsEvolution = isEvolution;
                Reset();
            }

            public bool IsEvolution { get; }

            public SurvivorSpellDefinition Definition { get; }

            public int Level { get; set; }

            public float CooldownRemaining { get; private set; }

            public bool Buffered { get; set; }

            public SurvivorSound CastSound { get; init; }

            public SurvivorSound? ImpactSound { get; init; }

            public void Tick(float delta)
            {
                CooldownRemaining = Math.Max(0f, CooldownRemaining - delta);
            }

            public void StartCooldown(float duration)
            {
                CooldownRemaining = duration;
            }

            public void Reset()
            {
                CooldownRemaining = 0f;
                Buffered = false;
                Level = Definition.StartsUnlocked && !IsEvolution ? 1 : 0;
            }
        }
    }
}

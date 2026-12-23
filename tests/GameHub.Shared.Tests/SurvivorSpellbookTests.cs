using System.Numerics;
using GameHub.Common;
using GameHub.Survivor;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public class SurvivorSpellbookTests
{
    private const float Step = 1f / 60f;

    private readonly FakeServices services = new();
    private readonly FakeSurvivorUi ui = new();
    private readonly SurvivorWorld world = new(seed: 5);

    public SurvivorSpellbookTests()
    {
        SurvivorMetaProgress.Reset();
        world.Add(new SurvivorGameManager(new SurvivorLaunch(Array.Empty<string>(), true, false), ui));
        Tick(world, 0.5f);
    }

    [Fact]
    public void EverySpellIsListedOnceAndUnlocksOnceCast()
    {
        OpenSpellbook();
        List<SurvivorSpellbookEntry> entries = ui.SpellbookPages.SelectMany(page => page.Entries).ToList();
        Assert.Equal(6, ui.SpellbookPages.Count);
        Assert.Equal(SurvivorSpells.All.Count + SurvivorEvolutions.All.Count, entries.Count);
        Assert.All(entries, entry => Assert.False(entry.Known));
        Assert.Equal(SurvivorEvolutions.All.Count, ui.SpellbookPages[^1].Entries.Count);

        SurvivorMetaProgress.RecordSpells(new[] { (SurvivorSpells.Fireball.Id, 3, 2), (SurvivorSpells.Armageddon.Id, 1, 0) });
        ui.Current!.Answer = 0;
        Tick(world, Step * 2f);
        OpenSpellbook();
        entries = ui.SpellbookPages.SelectMany(page => page.Entries).ToList();
        SurvivorSpellbookEntry fireball = Assert.Single(entries, entry => entry.Known && entry.Name == Name(SurvivorSpells.Fireball));
        Assert.Contains(fireball.Record, figure => figure.Value == "3");
        Assert.NotEmpty(fireball.Description);
        Assert.NotEmpty(fireball.Phrase);
        SurvivorSpellbookEntry armageddon = Assert.Single(entries, entry => entry.Known && entry.Name == Name(SurvivorSpells.Armageddon));
        Assert.Equal(Name(SurvivorSpells.MeteorShower), armageddon.Link!.FirstName);
        Assert.Equal(Name(SurvivorSpells.Fireball), armageddon.Link.SecondName);
        Assert.Equal(2, entries.Count(entry => entry.Known));
    }

    [Fact]
    public void FactsFollowTheEffectTree()
    {
        SurvivorSpellFacts fireball = SurvivorSpellFacts.Of(SurvivorSpells.Fireball);
        Assert.Equal(3f, fireball.Damage);
        Assert.Equal(700f, fireball.Range);
        Assert.Contains(SurvivorStatuses.Burn, fireball.Effects);

        SurvivorSpellFacts armageddon = SurvivorSpellFacts.Of(SurvivorSpells.Armageddon);
        Assert.Equal(6f, armageddon.Damage);
        Assert.Single(armageddon.Effects);
        Assert.All(SurvivorSpells.All, spell => Assert.NotEmpty(spell.Description));
        Assert.All(SurvivorSpells.All, spell => Assert.NotEmpty(spell.FrenchDescription));
    }

    [Fact]
    public void OnlySpellsAreInFrench()
    {
        SurvivorUpgradeDefinition level = SurvivorSpellLevelUpgradeEffect.CreateDefinition(SurvivorSpells.Fireball);
        Assert.Equal(SurvivorSpells.Fireball.FrenchDisplayName, level.DisplayNameFor(SpeechLanguage.French));
        Assert.Equal(level.Description, level.DescriptionFor(SpeechLanguage.French));

        SurvivorUpgradeDefinition evolution = SurvivorEvolutionUpgradeEffect.CreateDefinition(SurvivorEvolutions.All[0]);
        Assert.Contains(SurvivorEvolutions.All[0].FirstSpell!.DisplayNameFor(SpeechLanguage.French), evolution.DescriptionFor(SpeechLanguage.French));

        SurvivorUpgradeDefinition unlock = SurvivorUpgrades.UnlockBlackHole;
        Assert.Equal(SurvivorSpells.BlackHole.FrenchDisplayName, unlock.DisplayNameFor(SpeechLanguage.French));
        Assert.Equal(SurvivorUpgrades.ArcaneForce.DisplayName, SurvivorUpgrades.ArcaneForce.DisplayNameFor(SpeechLanguage.French));
        Assert.Equal(SurvivorUpgrades.ArcaneForce.Description, SurvivorUpgrades.ArcaneForce.DescriptionFor(SpeechLanguage.French));
    }

    [Fact]
    public void EveryPreviewLoopsItsSpellOnDummies()
    {
        List<SurvivorSpellDefinition> spells = SurvivorSpells.All.Concat(SurvivorEvolutions.All.Select(evolution => evolution.Evolved!)).ToList();
        foreach (SurvivorSpellDefinition spell in spells)
        {
            CountingCanvas canvas = new();
            using SurvivorSpellPreview preview = new(spell, ui);
            for (float elapsed = 0f; elapsed < 11f; elapsed += Step)
            {
                services.Clock.Frame++;
                preview.Tick(Step);
            }

            preview.Draw(canvas, new Vector2(560f, 340f));
            Assert.True(canvas.Triangles > 0, spell.Id);
        }

        Assert.Equal(1f, services.Clock.TimeScale);
    }

    [Fact]
    public void EverySpellHasItsOwnPreviewScene()
    {
        IEnumerable<SurvivorSpellDefinition> spells = SurvivorSpells.All.Concat(SurvivorEvolutions.All.Select(evolution => evolution.Evolved!));
        Assert.All(spells, spell => Assert.Contains(spell.Id, SurvivorSpellPreviews.Ids));
    }

    [Theory]
    [InlineData("meteor_shower")]
    [InlineData("armageddon")]
    [InlineData("cleaver")]
    [InlineData("earthshatter")]
    [InlineData("blade_cyclone")]
    [InlineData("echo")]
    [InlineData("reapers_harvest")]
    public void ShowcasePreviewsKillEveryDummy(string spellId)
    {
        SurvivorSpellDefinition spell = SurvivorSpells.All.Concat(SurvivorEvolutions.All.Select(evolution => evolution.Evolved!)).Single(candidate => candidate.Id == spellId);
        SurvivorSpellPreviewScene scene = SurvivorSpellPreviews.For(spell);
        SurvivorWorld preview = new(seed: 3);
        preview.Add(SurvivorGameManager.ForSpellPreview(spell.Id, scene, ui));
        Tick(preview, scene.Duration - 0.1f);
        Assert.Equal(0, preview.Enemies.Count);
    }

    private static string Name(SurvivorSpellDefinition spell) => spell.DisplayNameFor(GameHub.Platform.HubServices.UFeel.SpeechLanguage);

    private static void Tick(SurvivorWorld target, float seconds)
    {
        for (float elapsed = 0f; elapsed < seconds; elapsed += Step)
            target.Tick(Step, Step);
    }

    private void OpenSpellbook()
    {
        ui.Current!.Answer = 4;
        Tick(world, Step * 2f);
        Assert.Equal("Spellbook", ui.CurrentName);
    }

    private sealed class CountingCanvas : UiMeshCanvas
    {
        public int Triangles { get; private set; }

        public override Vector2 MeasureText(string text, int fontSize) => new(text.Length * fontSize, fontSize);

        protected override void OnBegin() => Triangles = 0;

        protected override void Submit(ReadOnlySpan<Vector2> mesh, ReadOnlySpan<Rgba> shades, ReadOnlySpan<int> order) => Triangles += order.Length / 3;

        protected override void DrawText(Matrix3x2 transform, Vector2 baseline, string text, int fontSize, Rgba color, int outlineSize, Rgba outlineColor)
        {
        }
    }
}

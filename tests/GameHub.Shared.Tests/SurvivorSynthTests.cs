using GameHub.Common.Synth;
using GameHub.Survivor;

namespace GameHub.Shared.Tests;

public class SurvivorSynthTests
{
    [Fact]
    public void EveryCueVariantHasASynth()
    {
        HashSet<string> sounds = SurvivorSynth.Sounds.Select(sound => sound.Name).ToHashSet();
        foreach (SurvivorCue cue in SurvivorCues.All)
            Assert.All(cue.Variants, variant => Assert.Contains(variant, sounds));
    }

    [Fact]
    public void EveryStageSongHasItsStems()
    {
        HashSet<string> stems = SurvivorMusicSynth.Stems.Select(stem => stem.Name).ToHashSet();
        foreach (SurvivorStageDefinition stage in SurvivorStages.All)
            Assert.All(SurvivorMusic.Layers, layer => Assert.Contains(stage.Music + layer.Stem, stems));
    }

    [Fact]
    public void SynthNamesAreUniquePerGroup()
    {
        Assert.Equal(SynthCatalog.All.Count, SynthCatalog.All.Select(sound => (sound.Group, sound.Name)).Distinct().Count());
        Assert.Equal(SurvivorSynth.Sounds.Count, SurvivorSynth.Sounds.Select(sound => sound.Name).Distinct().Count());
    }

    [Fact]
    public void SynthsAreDeterministic()
    {
        Assert.Equal(GameSynth.Shot(), GameSynth.Shot());
        Assert.Equal(SurvivorSynth.Sounds[0].Synthesize(), SurvivorSynth.Sounds[0].Synthesize());
    }
}

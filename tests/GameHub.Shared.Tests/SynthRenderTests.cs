using System.Text;
using GameHub.Common.Synth;
using GameHub.Survivor;

namespace GameHub.Shared.Tests;

public abstract class SynthRenderTests
{
    protected static void RenderAll(IEnumerable<(string Name, Func<float[]> Synthesize)> sounds)
    {
        Parallel.ForEach(sounds, sound =>
        {
            float[] samples = sound.Synthesize();
            float peak = 0f;
            foreach (float sample in samples)
            {
                Assert.True(float.IsFinite(sample), $"{sound.Name} has the sample {sample}");
                peak = MathF.Max(peak, MathF.Abs(sample));
            }

            Assert.True(peak is > 0.02f and <= 1f, $"{sound.Name} peaks at {peak}");
        });
    }
}

public sealed class HubSynthRenderTests : SynthRenderTests
{
    [Fact]
    public void EveryHubSoundIsAudibleAndNeverClips() => RenderAll(SynthCatalog.All.Select(sound => ($"{sound.Group} {sound.Name}", sound.Synthesize)));
}

public sealed class SurvivorSynthRenderTests : SynthRenderTests
{
    [Fact]
    public void EverySurvivorSoundIsAudibleAndNeverClips() => RenderAll(SurvivorSynth.Sounds);
}

public sealed class SurvivorMusicRenderTests : SynthRenderTests
{
    [Fact]
    public void EverySurvivorStemIsAudibleAndNeverClips() => RenderAll(SurvivorMusicSynth.Stems);
}

public sealed class ProceduralAudioTests
{
    [Fact]
    public void AWavFileHoldsTheClampedSamples()
    {
        string path = Path.GetTempFileName();
        try
        {
            ProceduralAudio.WriteWav(path, new[] { 0f, 1f, -2f });
            byte[] file = File.ReadAllBytes(path);
            Assert.Equal(50, file.Length);
            Assert.Equal("RIFF", Encoding.ASCII.GetString(file, 0, 4));
            Assert.Equal(ProceduralAudio.Rate, BitConverter.ToInt32(file, 24));
            Assert.Equal(6, BitConverter.ToInt32(file, 40));
            Assert.Equal(new short[] { 0, 32767, -32767 }, new[] { BitConverter.ToInt16(file, 44), BitConverter.ToInt16(file, 46), BitConverter.ToInt16(file, 48) });
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void SilenceStaysSilent()
    {
        Assert.All(ProceduralAudio.Normalize(new float[4], 0.5f), sample => Assert.Equal(0f, sample));
        Assert.Equal(new[] { 0.5f, -0.25f }, ProceduralAudio.Normalize(new[] { 2f, -1f }, 0.5f));
    }
}

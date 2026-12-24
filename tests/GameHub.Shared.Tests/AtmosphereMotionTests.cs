using GameHub.Common;
using GameHub.Horror;

namespace GameHub.Shared.Tests;

public sealed class AtmosphereMotionTests
{
    private const float Frame = 1f / 60f;

    private static readonly HorrorAtmosphere Dim = new()
    {
        LightColor = new Rgba(0f, 0f, 1f),
        LightLevel = 0.5f,
        LanternRange = 4f,
        Vignette = 0.8f,
        Desaturation = 0.6f,
        DroneGain = 0.1f,
        PulseGain = 0.2f,
        StringsGain = 0.3f,
        DrumsGain = 0.4f,
        HeartbeatGain = 0.3f,
        Bpm = 60f,
    };

    private readonly AtmosphereMotion motion = new(2, new Random(3));

    [Fact]
    public void EverythingGlidesToTheAtmosphere()
    {
        motion.Tick(Dim, 0f, Frame);
        Assert.InRange(motion.Color.B, AtmosphereMapper.Warm.B, 0.99f);
        Assert.InRange(motion.LightLevel(0), 0.9f, 1f);

        Run(Dim, 0f, 15f);
        Assert.Equal(1f, motion.Color.B, 2);
        Assert.Equal(0.5f, motion.LightLevel(0), 2);
        Assert.Equal(4f, motion.LanternRange, 2);
        Assert.Equal(0.8f, motion.Vignette, 2);
        Assert.Equal(0.6f, motion.Desaturation, 2);
        Assert.Equal(0.06f, motion.AmbientColor.B, 2);
        Assert.Equal(0.025f, motion.FogColor.B, 3);
        Assert.Equal(new[] { 0.1f, 0.2f, 0.3f, 0.4f }, Enumerable.Range(0, 4).Select(stem => MathF.Round(motion.StemVolume(stem), 2)));
    }

    [Fact]
    public void ABlackoutCutsTheLightsThenTheyComeBack()
    {
        Run(Dim, 0f, 15f);
        motion.Blackout(1f);
        motion.Blackout(0.2f);
        Run(Dim, 0f, 0.8f);
        Assert.Equal(0f, motion.LightLevel(1));
        Assert.Equal(0.024f, motion.AmbientColor.B, 3);

        Run(Dim, 0f, 0.3f);
        Assert.Equal(0.5f, motion.LightLevel(1), 2);
    }

    [Fact]
    public void ThePowerMakesTheLightsStronger()
    {
        motion.PowerOn();
        Assert.Equal(1.6f, motion.LightLevel(0), 3);
    }

    [Fact]
    public void FlickerDipsEachLightForAMoment()
    {
        HorrorAtmosphere flicker = Dim with { Flicker = 1f, LightLevel = 1f };
        int both = 0;
        int[] dips = new int[2];
        for (int i = 0; i < 1800; i++)
        {
            motion.Tick(flicker, 0f, Frame);
            bool first = motion.LightLevel(0) < 0.1f;
            bool second = motion.LightLevel(1) < 0.1f;
            dips[0] += first ? 1 : 0;
            dips[1] += second ? 1 : 0;
            both += first && second ? 1 : 0;
        }

        Assert.All(dips, dip => Assert.InRange(dip, 300, 1100));
        Assert.True(both < dips[0]);
    }

    [Fact]
    public void TheHeartBeatsAtTheGivenRateWithADoublePulse()
    {
        Assert.Equal(10, Run(Dim with { Bpm = 61f }, 0f, 10f));
        while (!motion.Tick(Dim, 0f, Frame))
        {
        }

        Assert.Equal(1f, motion.Pulse, 2);
        Assert.Equal(0.3f, motion.HeartbeatVolume);
        motion.Tick(Dim, 0f, HeartbeatSynth.DubDelay - 0.01f);
        float before = motion.Pulse;
        motion.Tick(Dim, 0f, 0.02f);
        Assert.True(motion.Pulse > before + 0.4f);
    }

    [Fact]
    public void DreadCoversTheMusicAndRaisesTheHeartbeat()
    {
        Run(Dim, 1f, 15f);
        Assert.Equal(0.08f, motion.StemVolume(3), 2);
        Assert.Equal(0.9f, motion.HeartbeatVolume);
    }

    private int Run(HorrorAtmosphere atmosphere, float dread, float seconds)
    {
        int beats = 0;
        for (float time = 0f; time < seconds; time += Frame)
            beats += motion.Tick(atmosphere, dread, Frame) ? 1 : 0;
        return beats;
    }
}

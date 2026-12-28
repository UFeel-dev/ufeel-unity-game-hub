using GameHub.EscapeRoom;

namespace GameHub.Shared.Tests;

public sealed class WindowMotionTests
{
    private const float Frame = 1f / 60f;

    private readonly WindowMotion motion = new();

    [Fact]
    public void SwaysWhileOpen()
    {
        float first = motion.CasementAngle(0f);
        Run(1f);

        Assert.NotEqual(first, motion.CasementAngle(0f));
        Assert.InRange(motion.CasementAngle(0f), 60f, 70f);
        Assert.Equal(0f, motion.ShutterTravel);
    }

    [Fact]
    public void ShutsTheCasementsBeforeTheShuttersMove()
    {
        Run(2f);
        motion.Close();
        while (!motion.AreCasementsShut)
        {
            Assert.Equal(0f, motion.ShutterTravel);
            motion.Tick(Frame);
        }

        Assert.Equal(0f, motion.CasementAngle(0f), 3);
    }

    [Fact]
    public void MovesWithoutAJump()
    {
        Run(2f);
        motion.Close();
        float angle = motion.CasementAngle(1f);
        float travel = 0f;
        for (int i = 0; i < 300; i++)
        {
            motion.Tick(Frame);
            Assert.InRange(angle - motion.CasementAngle(1f), 0f, 3f);
            Assert.InRange(motion.ShutterTravel - travel, 0f, 0.02f);
            angle = motion.CasementAngle(1f);
            travel = motion.ShutterTravel;
        }

        Assert.Equal(1f, travel);
    }

    private void Run(float seconds)
    {
        for (float time = 0f; time < seconds; time += Frame)
            motion.Tick(Frame);
    }
}

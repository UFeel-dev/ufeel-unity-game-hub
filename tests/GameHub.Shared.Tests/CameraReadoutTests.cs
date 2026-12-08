using GameHub.Common;
using Xunit;

public class CameraReadoutTests
{
    [Fact]
    public void ShortTextIsKept()
    {
        Assert.Equal("ouvre la porte", CameraReadout.Tail("ouvre la porte", 32));
    }

    [Fact]
    public void LongTextKeepsTheLatestWholeWords()
    {
        string tail = CameraReadout.Tail("allume la lumiere puis ouvre la porte du fond", 32);
        Assert.Equal("... puis ouvre la porte du fond", tail);
        Assert.True(tail.Length <= 32);
    }

    [Fact]
    public void SingleLongWordIsCut()
    {
        string tail = CameraReadout.Tail(new string('a', 50), 32);
        Assert.Equal(32, tail.Length);
        Assert.StartsWith("...", tail);
    }
}

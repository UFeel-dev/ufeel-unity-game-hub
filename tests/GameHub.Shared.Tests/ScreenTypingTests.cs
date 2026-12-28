using GameHub.EscapeRoom;

namespace GameHub.Shared.Tests;

public sealed class ScreenTypingTests
{
    private const string Text = "The right words open doors";

    [Fact]
    public void StartsWithTheCursorAlone()
    {
        Assert.Equal("_", new ScreenTyping(Text, 17).At(0f));
    }

    [Fact]
    public void AddsCharactersInOrder()
    {
        ScreenTyping typing = new(Text, 17);
        string previous = string.Empty;
        for (float time = 0f; time < 4f; time += 0.05f)
        {
            string typed = typing.At(time).TrimEnd('_');
            Assert.StartsWith(previous, typed);
            Assert.InRange(typed.Length - previous.Length, 0, 1);
            previous = typed;
        }

        Assert.Equal("The right words\nopen doors", previous);
    }

    [Fact]
    public void BlinksTheCursorOnceTyped()
    {
        ScreenTyping typing = new(Text, 17);

        Assert.EndsWith("_", typing.At(10.1f));
        Assert.EndsWith("doors", typing.At(10.6f));
    }

    [Fact]
    public void KeepsEveryLineWithinTheColumns()
    {
        foreach (EscapeRoomTexts texts in new[] { EscapeRoomTexts.French, EscapeRoomTexts.English })
        {
            string shown = new ScreenTyping(texts.TvClue, 17).At(60.6f);
            Assert.All(shown.Split('\n'), line => Assert.InRange(line.Length, 1, 17));
            Assert.Equal(texts.TvClue, shown.Replace('\n', ' '));
        }
    }
}

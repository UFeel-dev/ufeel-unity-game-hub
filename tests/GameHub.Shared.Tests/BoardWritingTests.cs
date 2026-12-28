using GameHub.EscapeRoom;

namespace GameHub.Shared.Tests;

public sealed class BoardWritingTests
{
    private const int Columns = 17;

    public static TheoryData<string> Clues => new() { EscapeRoomTexts.French.WindowClue, EscapeRoomTexts.English.WindowClue };

    [Theory]
    [MemberData(nameof(Clues))]
    public void ReadsAcrossBothBoards(string clue)
    {
        (string left, string right) = Split(clue);
        string[] leftLines = left.Split('\n');
        string[] rightLines = right.Split('\n');

        Assert.Equal(leftLines.Length, rightLines.Length);
        Assert.Equal(clue, string.Join(' ', leftLines.Zip(rightLines, (start, end) => $"{start} {end}")));
    }

    [Theory]
    [MemberData(nameof(Clues))]
    public void KeepsEveryLineOnItsBoard(string clue)
    {
        (string left, string right) = Split(clue);

        Assert.All($"{left}\n{right}".Split('\n'), line => Assert.InRange(line.Length, 1, Columns));
    }

    [Fact]
    public void BalancesTheLines()
    {
        Assert.Equal(("aa aa\naa aa", "aa aa\naa aa"), BoardWriting.Split("aa aa aa aa aa aa aa aa", 8f, line => line.Length));
    }

    [Fact]
    public void KeepsWordsWiderThanTheBoard()
    {
        Assert.Equal(("abcdefghijklmnopqrstuvwxyz", "a"), Split("abcdefghijklmnopqrstuvwxyz a"));
    }

    private static (string Left, string Right) Split(string text) => BoardWriting.Split(text, Columns, line => line.Length);
}

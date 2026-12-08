using UFeel;

namespace GameHub.Shared.Tests;

public class EscapeRoomTextsTests
{
    [Theory]
    [InlineData(EscapeStep.Light, "allume la lumière")]
    [InlineData(EscapeStep.Radio, "éteins la radio")]
    [InlineData(EscapeStep.Window, "ferme la fenêtre")]
    [InlineData(EscapeStep.BlueLight, "la lumière violette")]
    [InlineData(EscapeStep.Tv, "allume l'écran")]
    [InlineData(EscapeStep.Door, "ouvre la porte")]
    public void EveryFrenchCommandIsRecognized(EscapeStep step, string speech)
    {
        Assert.True(Recognizes(EscapeRoomTexts.French, step, speech));
    }

    [Theory]
    [InlineData(EscapeStep.Light, "turn on the light")]
    [InlineData(EscapeStep.Light, "switch on the lamp")]
    [InlineData(EscapeStep.Radio, "switch off the radio")]
    [InlineData(EscapeStep.Radio, "stop the radio")]
    [InlineData(EscapeStep.Window, "shut the window")]
    [InlineData(EscapeStep.BlueLight, "turn on the purple light")]
    [InlineData(EscapeStep.BlueLight, "the violet lamp")]
    [InlineData(EscapeStep.Tv, "switch on the television")]
    [InlineData(EscapeStep.Door, "open the door")]
    public void EveryEnglishCommandIsRecognized(EscapeStep step, string speech)
    {
        Assert.True(Recognizes(EscapeRoomTexts.English, step, speech));
    }

    [Theory]
    [InlineData(EscapeStep.Light, "turn off the light")]
    [InlineData(EscapeStep.Radio, "turn on the radio")]
    [InlineData(EscapeStep.Door, "allume la lumière")]
    public void AnotherEnglishCommandIsNotRecognized(EscapeStep step, string speech)
    {
        Assert.False(Recognizes(EscapeRoomTexts.English, step, speech));
    }

    [Fact]
    public void EnglishArticlesAreIgnored()
    {
        Assert.Equal(new[] { "turn", "on", "light" }, SpeechNormalizer.Tokenize("Turn on THE light!"));
    }

    [Fact]
    public void TheHintUsesTheWordsOfItsLanguage()
    {
        Assert.Equal("Dites :\n\"allume la lumière\"\nou \"active la lumière\"", EscapeRoomTexts.French.Hint(EscapeStep.Light));
        Assert.Equal("Say:\n\"turn on the light\"\nor \"switch on the light\"", EscapeRoomTexts.English.Hint(EscapeStep.Light));
        Assert.Equal("Say:\n\"the purple light\"\nor \"the violet light\"", EscapeRoomTexts.English.Hint(EscapeStep.BlueLight));
    }

    [Fact]
    public void TheEnglishVocabularyHoldsWholePhrases()
    {
        Assert.Contains("turn on the purple light", EscapeRoomTexts.English.Vocabulary);
        Assert.Contains("the violet lamp", EscapeRoomTexts.English.Vocabulary);
        Assert.Contains("stop the radio", EscapeRoomTexts.English.Vocabulary);
    }

    [Fact]
    public void ALanguageTheRoomDoesNotSpeakFallsBackToFrench()
    {
        Assert.Same(EscapeRoomTexts.French, EscapeRoomTexts.For(SpeechLanguage.German));
        Assert.Same(EscapeRoomTexts.English, EscapeRoomTexts.For(SpeechLanguage.English));
    }

    [Fact]
    public void TheFinishedRoomHasNoCommand()
    {
        Assert.Null(EscapeRoomTexts.English.Command(EscapeStep.Finished));
        Assert.Equal(string.Empty, EscapeRoomTexts.English.Hint(EscapeStep.Finished));
    }

    [Theory]
    [InlineData(EscapeStep.Light, "allume la lumière")]
    [InlineData(EscapeStep.Light, "active l'éclairage")]
    [InlineData(EscapeStep.BlueLight, "la lumière violette")]
    [InlineData(EscapeStep.Tv, "allume l'écran")]
    [InlineData(EscapeStep.Door, "alors ouvre la porte")]
    public void EveryFrenchUtteranceGivesItsCommand(EscapeStep step, string speech)
    {
        Assert.Equal(EscapeRoomTexts.French.CommandId(step), Listen(EscapeRoomTexts.French, speech));
    }

    [Theory]
    [InlineData("la lumière")]
    [InlineData("il faut vraiment allume la lumière là")]
    [InlineData("porte")]
    public void FrenchTalkGivesNoCommand(string speech)
    {
        Assert.Null(Listen(EscapeRoomTexts.French, speech));
    }

    [Fact]
    public void TheVocabularyHoldsFillersThatSoundLikeNoCommand()
    {
        Assert.Contains("vraiment", EscapeRoomTexts.French.Vocabulary);
        Assert.Contains("allume la lumière", EscapeRoomTexts.French.Vocabulary);
        Assert.DoesNotContain("on", EscapeRoomTexts.English.Vocabulary);
    }

    private static string? Listen(EscapeRoomTexts texts, string speech)
    {
        GameHub.Speech.VoiceListener listener = new(texts.Voice, new GameHub.Speech.VoiceMatchSettings { MaxExtraWords = 2 });
        List<string> actions = new();
        SpeechWord[] words = speech.Split(' ').Select(word => new SpeechWord(word, 0.9f, 0f, 0f)).ToArray();
        listener.Process(new SpeechUtterance(1, true, speech, words, 0.2f, 0.1f, 0), 0f, actions);
        return actions.SingleOrDefault();
    }

    private static bool Recognizes(EscapeRoomTexts texts, EscapeStep step, string speech)
    {
        SpeechCommandRecognizer recognizer = new();
        recognizer.SetCommand(texts.Command(step)!);
        return recognizer.ProcessSpeech(speech, 1f).IsValid;
    }
}

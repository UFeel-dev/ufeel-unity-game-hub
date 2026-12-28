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
    public void ThePromptUsesTheWordsOfItsLanguage()
    {
        Assert.Equal(new[] { "allume", "la lumière" }, EscapeRoomTexts.French.PromptParts(EscapeStep.Light));
        Assert.Equal(new[] { "turn on", "the light" }, EscapeRoomTexts.English.PromptParts(EscapeStep.Light));
        Assert.Equal(new[] { "the purple", "light" }, EscapeRoomTexts.English.PromptParts(EscapeStep.BlueLight));
        Assert.Equal("ou active la lumière", EscapeRoomTexts.French.PromptAlternative(EscapeStep.Light));
        Assert.Equal("or switch on the light", EscapeRoomTexts.English.PromptAlternative(EscapeStep.Light));
        Assert.Empty(EscapeRoomTexts.English.PromptParts(EscapeStep.Finished));
    }

    [Theory]
    [InlineData("turn on", true, false)]
    [InlineData("uh turn on the light", true, true)]
    [InlineData("switch on the lamp", true, true)]
    [InlineData("the lamp", false, true)]
    [InlineData("turn off", false, false)]
    public void HeardPartsFollowTheTranscript(string transcript, bool verb, bool thing)
    {
        Assert.Equal(new[] { verb, thing }, EscapeRoomTexts.English.Heard(EscapeStep.Light, transcript));
    }

    [Fact]
    public void FrenchHeardPartsIgnoreElisionAndAccents()
    {
        Assert.Equal(new[] { true, true }, EscapeRoomTexts.French.Heard(EscapeStep.Tv, "allume l'ecran"));
    }

    [Fact]
    public void TheRunKeepsATimePerStep()
    {
        EscapeRun run = new();
        run.Start(10f);
        run.Complete(31f);
        run.Complete(79f);
        run.Complete(90f);
        Assert.Equal(new[] { 21f, 48f, 11f }, run.Splits);
        Assert.Equal(80f, run.Total);
        Assert.Equal(1, run.Slowest());
        Assert.Equal("1:20", EscapeRun.Clock(run.Total));
        Assert.Equal("0:07", EscapeRun.Clock(7.9f));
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
        Assert.Equal(string.Empty, EscapeRoomTexts.English.PromptAlternative(EscapeStep.Finished));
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

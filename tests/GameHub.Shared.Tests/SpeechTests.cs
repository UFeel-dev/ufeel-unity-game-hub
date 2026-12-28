namespace GameHub.Shared.Tests;

public class SpeechTests
{
    private static readonly VoiceCommand Light = new(
        "light",
        VoicePart.Of("action", "allume", "active"),
        VoicePart.Of("object", "la lumière", "la lampe"));

    [Fact]
    public void TokensDropCasePunctuationAccentsAndArticles()
    {
        Assert.Equal(new[] { "allume", "lumiere" }, SpeechNormalizer.Tokenize("  Allume, LA lumière !"));
    }

    [Fact]
    public void ASpokenCommandIsRecognized()
    {
        SpeechCommandRecognizer recognizer = new();
        recognizer.SetCommand(Light.ToSpeechCommand());

        Assert.True(recognizer.ProcessSpeech("allume la lumière", 1f).IsValid);
    }

    [Fact]
    public void AnAlternativeIsRecognized()
    {
        SpeechCommandRecognizer recognizer = new();
        recognizer.SetCommand(Light.ToSpeechCommand());

        Assert.True(recognizer.ProcessSpeech("active la lampe", 1f).IsValid);
    }

    [Fact]
    public void AnIncompleteCommandIsNotRecognized()
    {
        SpeechCommandRecognizer recognizer = new();
        recognizer.SetCommand(Light.ToSpeechCommand());

        Assert.False(recognizer.ProcessSpeech("la lumière", 1f).IsValid);
        Assert.False(recognizer.ProcessSpeech("ouvre la porte", 2f).IsValid);
    }

    [Fact]
    public void PartsSpokenFarApartAreNotCombined()
    {
        SpeechCommandRecognizer recognizer = new(recognitionWindowSeconds: 4f);
        recognizer.SetCommand(Light.ToSpeechCommand());

        Assert.False(recognizer.ProcessSpeech("allume", 1f).IsValid);
        Assert.False(recognizer.ProcessSpeech("la lumière", 10f).IsValid);
    }

    [Fact]
    public void NothingIsRecognizedWithoutACommandOrSpeech()
    {
        SpeechCommandRecognizer recognizer = new();
        Assert.False(recognizer.ProcessSpeech("allume la lumière", 1f).IsValid);

        recognizer.SetCommand(Light.ToSpeechCommand());
        Assert.False(recognizer.ProcessSpeech(" ", 1f).IsValid);

        recognizer.SetCommand(new SpeechCommand("empty", Array.Empty<SpeechConcept>()));
        Assert.False(recognizer.ProcessSpeech("allume", 1f).IsValid);
    }

    [Fact]
    public void TheSameSpeechCountsAgainAfterTheWindow()
    {
        SpeechCommandRecognizer recognizer = new(recognitionWindowSeconds: 4f);
        recognizer.SetCommand(Light.ToSpeechCommand());
        Assert.True(recognizer.ProcessSpeech("allume la lumière", 1f).IsValid);
        Assert.True(recognizer.ProcessSpeech("allume la lumière", 2f).IsValid);

        SpeechRecognitionResult later = recognizer.ProcessSpeech("allume la lumière", 10f);
        Assert.True(later.IsValid);
        Assert.Equal(2, later.Matches.Count);
    }

    [Theory]
    [InlineData("lumiere", "lumière", true)]
    [InlineData("lumeire", "lumière", true)]
    [InlineData("feu", "peu", false)]
    [InlineData("porte", "forte", true)]
    [InlineData("", "porte", false)]
    [InlineData("porte", "!", false)]
    public void ShortWordsMustMatchMoreClosely(string spoken, string expected, bool matched)
    {
        Assert.Equal(matched, SpeechMatcher.Match(spoken, expected, 0.7f).Matched);
    }

    [Fact]
    public void AnEmptyPhraseIsNeverHeard()
    {
        VoiceCommand command = new("odd", VoicePart.Of("article", "la"), VoicePart.OptionalOf("more", "vite"));

        Assert.Equal(new[] { false }, command.Heard("la lumière"));
        Assert.Empty(SpeechNormalizer.Tokenize("  "));
        Assert.Null(command.Alternative());
        Assert.Equal(new[] { "la", "la vite" }, command.Phrases());
    }

    [Fact]
    public void TheRoomHasNoCommandOnceFinished()
    {
        Assert.Null(EscapeRoomTexts.French.Command(EscapeStep.Finished));
        Assert.Equal("LightOn", EscapeRoomTexts.French.Command(EscapeStep.Light)!.Id);
        Assert.Null(EscapeRoomTexts.French.CommandId(EscapeStep.Finished));
        Assert.Empty(EscapeRoomTexts.French.Heard(EscapeStep.Finished, "allume"));
        Assert.Empty(EscapeRoomTexts.French.PromptAlternative(EscapeStep.Finished));
    }

    [Fact]
    public void EveryAlternativeIsInTheVocabulary()
    {
        Assert.Equal(
            new[] { "allume la lumière", "allume la lampe", "active la lumière", "active la lampe" },
            Light.Phrases());
    }
}

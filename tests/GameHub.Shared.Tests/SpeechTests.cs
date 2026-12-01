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
    public void EveryAlternativeIsInTheVocabulary()
    {
        Assert.Equal(
            new[] { "allume la lumière", "allume la lampe", "active la lumière", "active la lampe" },
            Light.Phrases());
    }
}

using GameHub.Speech;
using UFeel;

namespace GameHub.Shared.Tests;

public class VoiceTests
{
    private static readonly VoicePhrase[] SpellPhrases =
    {
        new("fireball", "boule de feu"),
        new("shield", "bouclier"),
        new("whirlwind", "tourbillon"),
        new("cleaver", "hachoir"),
        new("nova", "nova"),
        new("arcane", "nova arcanique"),
        new("screen", "allume l'écran"),
    };

    private static readonly VoiceCombo BladeCyclone = new("cyclone", "cleaver", "whirlwind");

    [Fact]
    public void AFullPhraseIsACommand()
    {
        VoiceParse parse = Parse(Final(("boule", 0.9f), ("de", 0.8f), ("feu", 0.9f)));

        Assert.Equal(VoiceRejection.None, parse.Rejection);
        Assert.Equal("fireball", Assert.Single(parse.Hits).CommandId);
    }

    [Fact]
    public void APartOfAPhraseIsNoCommand()
    {
        Assert.Equal(VoiceRejection.NoCommand, Parse(Final(("feu", 0.95f))).Rejection);
    }

    [Fact]
    public void ALowConfidenceWordRejectsItsCommand()
    {
        VoiceParse parse = Parse(Final(("boule", 0.2f), ("feu", 0.95f)));

        Assert.Equal(VoiceRejection.LowConfidence, parse.Rejection);
        Assert.Empty(parse.Hits);
    }

    [Fact]
    public void OneExtraWordIsAccepted()
    {
        VoiceParse parse = Parse(Final(("vite", 0.9f), ("bouclier", 0.9f)));

        Assert.Equal(1, parse.ExtraWords);
        Assert.Equal("shield", Assert.Single(parse.Hits).CommandId);
    }

    [Fact]
    public void TalkAroundACommandRejectsIt()
    {
        VoiceParse parse = Parse(Final(("il", 0.9f), ("faut", 0.9f), ("bouclier", 0.9f), ("vraiment", 0.9f)));

        Assert.Equal(VoiceRejection.TooManyExtraWords, parse.Rejection);
        Assert.Empty(parse.Hits);
    }

    [Fact]
    public void UnknownWordsCountAsExtraWords()
    {
        VoiceParse parse = Parse(Final(("[unk]", 0.5f), ("bouclier", 0.9f), ("[unk]", 0.5f)));

        Assert.Equal(VoiceRejection.TooManyExtraWords, parse.Rejection);
    }

    [Fact]
    public void ArticlesAreNeitherCommandsNorExtraWords()
    {
        VoiceParse parse = Parse(Final(("le", 0.9f), ("bouclier", 0.9f), ("la", 0.9f)));

        Assert.Equal(0, parse.ExtraWords);
        Assert.Single(parse.Hits);
    }

    [Fact]
    public void ElidedArticlesAreOptional()
    {
        Assert.Equal("screen", Assert.Single(Parse(Final(("allume", 0.9f), ("l'écran", 0.9f))).Hits).CommandId);
        Assert.Equal("screen", Assert.Single(Parse(Final(("allume", 0.9f), ("ecran", 0.9f))).Hits).CommandId);
    }

    [Fact]
    public void TheLongestPhraseWins()
    {
        VoiceParse parse = Parse(Final(("nova", 0.9f), ("arcanique", 0.9f)));

        Assert.Equal("arcane", Assert.Single(parse.Hits).CommandId);
    }

    [Fact]
    public void TheTextIsUsedWithoutWords()
    {
        SpeechUtterance utterance = new(1, true, "bouclier", Array.Empty<SpeechWord>(), 0.2f, 0.1f, 0);

        Assert.Equal("shield", Assert.Single(Parse(utterance).Hits).CommandId);
    }

    [Fact]
    public void AQuietUtteranceIsRejected()
    {
        VoiceMatchSettings settings = new() { MinPeakLevel = 0.3f };
        VoiceUtteranceParser parser = new(new VoiceVocabulary(SpellPhrases), settings);

        Assert.Equal(VoiceRejection.TooQuiet, parser.Parse(Final(("bouclier", 0.9f))).Rejection);
    }

    [Fact]
    public void FillersThatSoundLikeCommandWordsAreDropped()
    {
        VoiceVocabulary vocabulary = new(
            new[] { new VoicePhrase("hole", "trou noir"), new VoicePhrase("leap", "bond") },
            new[] { "où", "bon", "vite", "noir" });

        Assert.Equal(new[] { "vite" }, vocabulary.Fillers);
        Assert.Equal(new[] { "trou noir", "bond", "vite" }, vocabulary.GrammarPhrases());
    }

    [Fact]
    public void DefaultFillersAreFilteredAgainstTheCommands()
    {
        VoiceVocabulary vocabulary = new(SpellPhrases, VoiceFillers.For(SpeechLanguage.French));

        Assert.Contains("vraiment", vocabulary.Fillers);
        Assert.DoesNotContain(vocabulary.Fillers, filler => vocabulary.IsCommandWord(VoiceWords.Key(filler)));
    }

    [Fact]
    public void AComboInOneUtteranceWorksInEitherOrder()
    {
        Assert.Equal(new[] { "cyclone" }, Resolve(0f, "whirlwind", "cleaver"));
        Assert.Equal(new[] { "cyclone" }, Resolve(0f, "cleaver", "whirlwind"));
    }

    [Fact]
    public void TwoCommandsWithoutComboGiveTheFirstOnly()
    {
        Assert.Equal(new[] { "shield" }, Resolve(0f, "shield", "fireball"));
    }

    [Fact]
    public void TheFirstCommandOfAComboWaitsForTheSecond()
    {
        VoiceSequenceResolver resolver = Resolver();
        List<string> actions = new();

        resolver.Submit(Hits("cleaver"), 0f, actions);
        Assert.Empty(actions);
        Assert.Equal("cleaver", resolver.Held);

        resolver.Submit(Hits("whirlwind"), 0.5f, actions);
        Assert.Equal(new[] { "cyclone" }, actions);
        Assert.Null(resolver.Held);
    }

    [Fact]
    public void AHeldCommandIsCastAfterTheGrace()
    {
        VoiceSequenceResolver resolver = Resolver();
        List<string> actions = new();
        resolver.Submit(Hits("cleaver"), 0f, actions);

        resolver.Tick(0.7f, actions);
        Assert.Empty(actions);
        resolver.Tick(0.8f, actions);
        Assert.Equal(new[] { "cleaver" }, actions);
    }

    [Fact]
    public void AnotherCommandReleasesTheHeldOne()
    {
        VoiceSequenceResolver resolver = Resolver();
        List<string> actions = new();
        resolver.Submit(Hits("cleaver"), 0f, actions);

        resolver.Submit(Hits("shield"), 0.3f, actions);

        Assert.Equal(new[] { "cleaver", "shield" }, actions);
    }

    [Fact]
    public void TheSecondCommandOfAComboIsNeverHeld()
    {
        Assert.Equal(new[] { "whirlwind" }, Resolve(0f, "whirlwind"));
    }

    [Fact]
    public void NothingIsHeldWithoutAvailableCombos()
    {
        VoiceSequenceResolver resolver = new(0.8f);
        List<string> actions = new();

        resolver.Submit(Hits("cleaver"), 0f, actions);

        Assert.Equal(new[] { "cleaver" }, actions);
    }

    [Fact]
    public void AListenerActsOnFinalsOnly()
    {
        VoiceListener listener = Listener(new VoiceMatchSettings());
        List<string> actions = new();

        listener.Process(Partial(1, "bouclier"), 0f, actions);
        Assert.Empty(actions);
        listener.Process(Final(("bouclier", 0.9f)), 0.1f, actions);
        Assert.Equal(new[] { "shield" }, actions);
    }

    [Fact]
    public void StablePartialsActOnceBeforeTheFinal()
    {
        VoiceListener listener = Listener(new VoiceMatchSettings { StablePartials = 2 });
        List<string> actions = new();
        List<VoiceDecision> decisions = new();
        listener.Decided += decisions.Add;

        listener.Process(Partial(1, "bouclier"), 0f, actions);
        Assert.Empty(actions);
        listener.Process(Partial(1, "bouclier"), 0.1f, actions);
        Assert.Equal(new[] { "shield" }, actions);
        listener.Process(Final(("bouclier", 0.9f)), 0.2f, actions);

        Assert.Single(actions);
        Assert.True(Assert.Single(decisions).Early);
    }

    [Fact]
    public void ListenerDecisionsExplainRejections()
    {
        VoiceListener listener = Listener(new VoiceMatchSettings());
        VoiceDecision? decision = null;
        listener.Decided += value => decision = value;

        listener.Process(Final(("feu", 0.9f)), 0f, new List<string>());

        Assert.NotNull(decision);
        Assert.Equal(VoiceRejection.NoCommand, decision!.Parse.Rejection);
        Assert.Empty(decision.Actions);
    }

    [Fact]
    public void SilenceIsNoCommand()
    {
        VoiceParse parse = Parse(Final());

        Assert.Equal(VoiceRejection.NoWords, parse.Rejection);
        Assert.Empty(parse.Hits);
    }

    [Fact]
    public void APartialWithoutACommandStartsTheWaitAgain()
    {
        VoiceListener listener = Listener(new VoiceMatchSettings { StablePartials = 2 });
        List<string> actions = new();
        listener.Process(Partial(1, "bouclier"), 0f, actions);
        listener.Process(Partial(1, "vite"), 0.1f, actions);
        listener.Process(Partial(1, "bouclier"), 0.2f, actions);
        Assert.Empty(actions);

        listener.Process(Partial(1, "bouclier"), 0.3f, actions);
        Assert.Equal(new[] { "shield" }, actions);
        Assert.Equal(2, listener.Settings.StablePartials);
    }

    [Fact]
    public void APhraseNeedsACommandAndAWord()
    {
        Assert.Throws<ArgumentNullException>(() => new VoicePhrase(null!, "nova"));
        Assert.Throws<ArgumentException>(() => new VoicePhrase("nova", "la"));
    }

    [Fact]
    public void FillersFollowTheLanguage()
    {
        Assert.Same(VoiceFillers.French, VoiceFillers.For(SpeechLanguage.French));
        Assert.Same(VoiceFillers.English, VoiceFillers.For(SpeechLanguage.English));
        Assert.Empty(VoiceFillers.For((SpeechLanguage)99));
        Assert.Equal(new[] { "vite" }, new VoiceVocabulary(SpellPhrases, new[] { "vite", "!", "nova", "vite" }).Fillers);
    }

    private static VoiceParse Parse(SpeechUtterance utterance)
    {
        return new VoiceUtteranceParser(new VoiceVocabulary(SpellPhrases), new VoiceMatchSettings()).Parse(utterance);
    }

    private static VoiceListener Listener(VoiceMatchSettings settings)
    {
        return new VoiceListener(new VoiceVocabulary(SpellPhrases), settings);
    }

    private static VoiceSequenceResolver Resolver()
    {
        VoiceSequenceResolver resolver = new(0.8f);
        resolver.SetCombos(new[] { BladeCyclone });
        return resolver;
    }

    private static List<string> Resolve(float now, params string[] commands)
    {
        List<string> actions = new();
        Resolver().Submit(Hits(commands), now, actions);
        return actions;
    }

    private static VoiceHit[] Hits(params string[] commands)
    {
        return commands.Select(command => new VoiceHit(SpellPhrases.First(phrase => phrase.CommandId == command), 0.9f, 0f, 0.5f)).ToArray();
    }

    private static SpeechUtterance Final(params (string Word, float Confidence)[] words)
    {
        SpeechWord[] spoken = words.Select((word, index) => new SpeechWord(word.Word, word.Confidence, index * 0.3f, (index * 0.3f) + 0.25f)).ToArray();
        string text = string.Join(" ", words.Select(word => word.Word).Where(word => word != SpeechWord.UnknownText));
        return new SpeechUtterance(1, true, text, spoken, 0.2f, 0.1f, 0);
    }

    private static SpeechUtterance Partial(long id, string text)
    {
        SpeechWord[] words = text.Split(' ').Select(word => new SpeechWord(word, 1f, 0f, 0f)).ToArray();
        return new SpeechUtterance(id, false, text, words, 0.2f, 0.1f, 0);
    }
}

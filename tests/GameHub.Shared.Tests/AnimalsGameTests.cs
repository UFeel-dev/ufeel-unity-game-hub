using GameHub.Animals;
using GameHub.Common;
using UFeel;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class AnimalsGameTests
{
    private const float Frame = 0.1f;

    private readonly FakeServices services = new();
    private readonly Stage stage = new();
    private readonly AnimalsGame game;
    private bool left;

    public AnimalsGameTests()
    {
        services.Flow.HubLoading = () => left = true;
        PlayerScene.Reset();
        services.Flow.LoadedScene = "Animals";
        game = new AnimalsGame(stage, new Random(2));
    }

    [Fact]
    public void ALevelStartsWithItsNewAnimal()
    {
        Assert.Equal(("Level 1", "Show happiness to the cat"), stage.Card);
        Run(4.8f);
        Assert.Null(stage.Animal);
        Run(0.4f);
        Assert.Null(stage.Card);
        Assert.Equal(AnimalType.Cat, stage.Animal);
        Assert.Equal(AnimalType.Cat, stage.Meter);
    }

    [Fact]
    public void TheMeterFillsWithTheRightEmotionOnly()
    {
        Run(5.2f);
        Feel(EmotionType.Happy);
        Run(1f);
        Assert.True(stage.IsRising);
        float reached = stage.Progress;
        Assert.InRange(reached, 0.35f, 0.45f);

        Feel(EmotionType.Sad);
        Run(1f);
        Assert.False(stage.IsRising);
        Assert.InRange(stage.Progress, reached - 0.17f, reached - 0.1f);
        Run(5f);
        Assert.Equal(0f, stage.Progress);
    }

    [Fact]
    public void EveryAnimalMatchedWinsTheGame()
    {
        List<AnimalType> met = new();
        for (int i = 0; i < 6000 && !left; i++)
        {
            if (stage.Animal is AnimalType animal)
            {
                if (stage.Progress == 0f)
                    met.Add(animal);
                Feel(AnimalDefinition.All[(int)animal].Emotion);
            }

            game.Tick(Frame);
        }

        Assert.True(left);
        Assert.Equal(5, stage.Level);
        Assert.Equal(15, stage.Score);
        Assert.Equal(("You win", "15 animals matched"), stage.Card);
        Assert.Contains("Level 5 cleared", stage.Titles);
        Assert.Equal(Enumerable.Range(1, 5).Select(level => $"Level {level}"), stage.Titles.Where(title => title.StartsWith("Level", StringComparison.Ordinal) && !title.EndsWith("cleared", StringComparison.Ordinal)));
        Assert.Equal(Enum.GetValues<AnimalType>().Order(), met.Distinct().Order());
        Assert.Equal(SoundCue.Win, services.Sounds.Played[^1]);

        left = false;
        Run(10f);
        Assert.False(left);
    }

    [Fact]
    public void TimeUpEndsTheGame()
    {
        Run(5.2f);
        Feel(EmotionType.Happy);
        Run(3f);
        Assert.Equal(1, stage.Score);
        Run(1.8f + 5.2f);
        Assert.Equal(AnimalType.Deer, stage.Animal);
        Run(45f);

        Assert.Equal(("Time's up", "1 animal matched"), stage.Card);
        Assert.Null(stage.Meter);
        Assert.Equal(0f, stage.Time);
        Assert.Equal(SoundCue.Fail, services.Sounds.Played[^1]);
    }

    [Fact]
    public void NoAnimalComesAfterTheTimeIsUp()
    {
        Run(5.2f);
        Feel(EmotionType.Happy);
        Run(3f);
        Run(1.8f + 5.2f);
        while (stage.Time > 3f)
            game.Tick(Frame);
        Feel(EmotionType.Surprised);
        while (stage.Animal != null)
            game.Tick(Frame);
        while (stage.Card == null)
            game.Tick(Frame);

        Run(3f);
        Assert.Null(stage.Animal);
        Assert.Null(stage.Meter);
        Assert.Equal("Time's up", stage.Card.Value.Title);
    }

    private void Feel(EmotionType emotion) => services.UFeel.Emotions = TestEmotions.Felt(emotion);

    private void Run(float seconds)
    {
        for (float time = 0f; time < seconds; time += Frame)
            game.Tick(Frame);
    }

    private sealed class Stage : IAnimalsStage
    {
        public (string Title, string Subtitle)? Card { get; private set; }

        public List<string> Titles { get; } = new();

        public AnimalType? Animal { get; private set; }

        public AnimalType? Meter { get; private set; }

        public float Progress { get; private set; }

        public bool IsRising { get; private set; }

        public int Level { get; private set; }

        public int Score { get; private set; }

        public float Time { get; private set; }

        public void SetLevel(int level) => Level = level;

        public void SetTime(float seconds) => Time = seconds;

        public void SetScore(int matched) => Score = matched;

        public void ShowCard(string title, string subtitle, Rgba accent)
        {
            Card = (title, subtitle);
            Titles.Add(title);
        }

        public void HideCard() => Card = null;

        public void AddAnimal(AnimalType animal)
        {
            Assert.Null(Animal);
            Animal = animal;
            Progress = 0f;
        }

        public void RemoveAnimal() => Animal = null;

        public void ShowMeter(AnimalType animal) => Meter = animal;

        public void SetMeter(float progress, bool rising) => (Progress, IsRising) = (progress, rising);

        public void HideMeter() => Meter = null;
    }
}

using GameHub.Common;

namespace GameHub.Shared.Tests;

[Collection(HubServicesCollection.Name)]
public sealed class KeyBindingsTests
{
    private const int FirstKey = 100;
    private const int Reserved = 13;

    private readonly FakeServices services = new();
    private readonly KeyBindings keys = New();

    [Fact]
    public void EveryActionStartsWithItsOwnKey()
    {
        foreach (KeyAction action in Enum.GetValues<KeyAction>())
            Assert.Equal(DefaultKey(action), keys.Get(action));
    }

    [Fact]
    public void ANewKeyIsKeptForTheNextStart()
    {
        int version = keys.Version;
        Assert.Null(keys.Set(KeyAction.Jump, 7));
        Assert.NotEqual(version, keys.Version);
        Assert.Equal(7, keys.Get(KeyAction.Jump));
        Assert.Equal(7, New().Get(KeyAction.Jump));
    }

    [Fact]
    public void AKeyInUseIsSwapped()
    {
        Assert.Equal(KeyAction.Interact, keys.Set(KeyAction.Jump, DefaultKey(KeyAction.Interact)));
        Assert.Equal(DefaultKey(KeyAction.Interact), keys.Get(KeyAction.Jump));
        Assert.Equal(DefaultKey(KeyAction.Jump), keys.Get(KeyAction.Interact));
    }

    [Fact]
    public void ResettingBringsTheFirstKeysBack()
    {
        keys.Set(KeyAction.Jump, 7);
        keys.Reset();
        Assert.Equal(DefaultKey(KeyAction.Jump), keys.Get(KeyAction.Jump));
        Assert.Equal(DefaultKey(KeyAction.Jump), New().Get(KeyAction.Jump));
    }

    [Fact]
    public void ASavedKeyThatCannotBeBoundIsIgnored()
    {
        services.Preferences.SetInt("GameHub.Keys.Jump", Reserved);
        Assert.Equal(DefaultKey(KeyAction.Jump), New().Get(KeyAction.Jump));
    }

    private static int DefaultKey(KeyAction action) => FirstKey + (int)action;

    private static KeyBindings New() => new(DefaultKey, key => key != Reserved);
}

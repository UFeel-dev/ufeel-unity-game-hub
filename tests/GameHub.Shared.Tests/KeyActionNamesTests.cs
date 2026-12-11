using System;
using System.Linq;
using GameHub.Common;
using Xunit;

public sealed class KeyActionNamesTests
{
    [Fact]
    public void EveryActionHasExactlyOneCategory()
    {
        KeyAction[] listed = KeyActionNames.Categories.SelectMany(category => category.Actions).ToArray();

        Assert.Equal(Enum.GetValues(typeof(KeyAction)).Cast<KeyAction>().OrderBy(action => action), listed.OrderBy(action => action));
    }

    [Fact]
    public void LabelsAreUniqueWithinACategory()
    {
        foreach ((_, KeyAction[] actions) in KeyActionNames.Categories)
            Assert.Equal(actions.Length, actions.Select(KeyActionNames.Of).Distinct().Count());
    }
}

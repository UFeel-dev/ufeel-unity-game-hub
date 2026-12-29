using GameHub.Common;
using NUnit.Framework;
using UFeel;
using UnityEngine;

namespace GameHub.Tests
{
    [SetUpFixture]
    public sealed class PlayModeSetup
    {
        [OneTimeSetUp]
        public void StartAnAutomatedRunWithoutUFeel()
        {
            AutomatedRun.IsOn = true;
            foreach (UFeelScreens screens in Object.FindObjectsByType<UFeelScreens>(FindObjectsSortMode.None))
                Object.DestroyImmediate(screens.gameObject);
            new GameObject(nameof(UFeelScreens)).AddComponent<UFeelScreens>();

            foreach (UFeelAPI api in Object.FindObjectsByType<UFeelAPI>(FindObjectsSortMode.None))
                Object.DestroyImmediate(api.gameObject);
        }
    }
}

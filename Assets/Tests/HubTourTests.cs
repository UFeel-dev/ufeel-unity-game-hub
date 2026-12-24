using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using GameHub.Common;
using GameHub.Hub;
using NUnit.Framework;
using UFeel;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace GameHub.Tests
{
    public sealed class HubTourTests
    {
        private const float StepSeconds = 60f;

        [OneTimeSetUp]
        public void TurnUFeelOff()
        {
            foreach (UFeelAPI api in Object.FindObjectsByType<UFeelAPI>(FindObjectsSortMode.None))
                Object.DestroyImmediate(api.gameObject);
        }

        [UnityTest]
        public IEnumerator WalksIntoARoomAndComesBack([Values("Car", "EscapeRoom")] string room)
        {
            yield return OpenHub();
            WalkTo(room);
            yield return Until(() => PlayerScene.Name == room, $"the player enters {room}");
            yield return new WaitForSecondsRealtime(1f);
            Assert.That(SceneLoader.IsHubActive, Is.False);

            GameFlow.ReturnToHub();
            yield return Until(() => PlayerScene.Name == SceneNames.Hub && SceneManager.sceneCount == 1, "the hub comes back");
            Assert.That(SceneLoader.Instance!.HasPendingRoom, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator AnotherDoorClosesTheOpenRoom()
        {
            yield return OpenHub();
            WalkTo("Car");
            yield return Until(() => SceneLoader.Instance!.HasPendingRoom, "the door opens");
            SceneLoader.Instance!.StopWalking();
            Assert.That(GameFlow.IsInHub, Is.True);

            WalkTo("EscapeRoom");
            yield return Until(() => PlayerScene.Name == "EscapeRoom", "the player enters the other room");
            Assert.That(SceneManager.GetSceneByName("Car").isLoaded, Is.False);
        }

        [TearDown]
        public void Reset() => Time.timeScale = 1f;

        private static IEnumerator OpenHub()
        {
            yield return SceneManager.LoadSceneAsync(SceneNames.Hub);
            yield return new WaitForSecondsRealtime(1f);

            // * leaves the privacy and welcome screens unanswered, so the settings of this computer stay as they are
            UiFocus.Reset();
            yield return null;
        }

        private static void WalkTo(string room)
        {
            DoorSelectionManager manager = Object.FindAnyObjectByType<DoorSelectionManager>();
            DoorIdentifier door = Object.FindObjectsByType<DoorIdentifier>(FindObjectsSortMode.None)
                .First(door => door.TryGetComponent(out DoorReferences references) && references.Trigger != null && references.Trigger.TargetSceneName == room);
            MethodInfo goTo = typeof(DoorSelectionManager).GetMethod("GoTo", BindingFlags.Instance | BindingFlags.NonPublic)!;
            goTo.Invoke(manager, new object[] { new HubDoor(door.DoorId, door.Number, door.DoorName, default, false), true });
        }

        private static IEnumerator Until(Func<bool> condition, string step)
        {
            float end = Time.realtimeSinceStartup + StepSeconds;
            while (!condition())
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(end), $"Timed out before {step}");
                yield return null;
            }
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using GameHub.Common;
using GameHub.Hub;
using GameHub.Platform;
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
        public IEnumerator EntersARoomWithoutWalking()
        {
            yield return OpenHub();
            WalkTo("Car");
            yield return Until(() => SceneLoader.Instance!.HasPendingRoom, "the door opens");

            Choose("EnterNow", DoorOf("EscapeRoom"));
            yield return Until(() => PlayerScene.Name == "EscapeRoom" && !SceneLoader.Instance!.IsEntering, "the player enters the other room");
            Assert.That(SceneManager.GetSceneByName("Car").isLoaded, Is.False);
        }

        [UnityTest]
        public IEnumerator TheFinishOfCarOpensOnTheLobby()
        {
            yield return OpenHub();
            WalkTo("Car");
            yield return Until(() => PlayerScene.Name == "Car", "the player enters Car");
            yield return new WaitForSecondsRealtime(1f);
            Assert.That(HubView.Screen == null, Is.True);

            Transform finish = GameObject.Find("FinishLine").transform;
            Rigidbody vehicle = GameObject.Find("Vehicle").GetComponent<Rigidbody>();
            vehicle.position = finish.TransformPoint(new Vector3(-30f, 1f, 3f));
            yield return Until(() => HubView.Screen != null && HubView.Screen.sharedMaterial.mainTexture is RenderTexture, "the lobby shows in the door");

            GameFlow.ReturnToHub();
            yield return Until(() => PlayerScene.Name == SceneNames.Hub && SceneManager.sceneCount == 1, "the hub comes back");
            yield return null;
            Assert.That(HubView.Screen == null, Is.True);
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

        [UnityTest]
        public IEnumerator ClosingAnOpenRoomStopsTheMicrophone()
        {
            yield return OpenHub();
            WalkTo("EscapeRoom");
            yield return Until(() => SceneLoader.Instance!.HasPendingRoom, "the door opens");
            SceneLoader.Instance!.StopWalking();

            IUFeel ufeel = HubServices.UFeel;
            IUFeel watched = DispatchProxy.Create<IUFeel, CallRecorder>();
            CallRecorder calls = (CallRecorder)watched;
            calls.Target = ufeel;
            Install(watched);
            WalkTo("Car");
            yield return Until(() => PlayerScene.Name == "Car", "the player enters the other room");
            Install(ufeel);
            Assert.That(calls.Names, Does.Contain(nameof(IUFeel.StopSpeech)));
        }

        [TearDown]
        public void Reset() => Time.timeScale = 1f;

        private static void Install(IUFeel ufeel)
        {
            HubServices.Install(HubServices.Preferences, HubServices.Clock, HubServices.Log, ufeel, HubServices.Sounds, HubServices.Keys, HubServices.Display, HubServices.Flow);
        }

        private static IEnumerator OpenHub()
        {
            yield return SceneManager.LoadSceneAsync(SceneNames.Hub);
            yield return new WaitForSecondsRealtime(1f);

            UiFocus.Reset();
            yield return null;
        }

        private static void WalkTo(string room) => Choose("GoTo", DoorOf(room), true);

        private static HubDoor DoorOf(string room)
        {
            DoorIdentifier door = Object.FindObjectsByType<DoorIdentifier>(FindObjectsSortMode.None)
                .First(door => door.TryGetComponent(out DoorReferences references) && references.Trigger != null && references.Trigger.TargetSceneName == room);
            return new HubDoor(door.DoorId, door.Number, door.DoorName, default, false);
        }

        private static void Choose(string method, params object[] arguments)
        {
            DoorSelectionManager manager = Object.FindAnyObjectByType<DoorSelectionManager>();
            typeof(DoorSelectionManager).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(manager, arguments);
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

        public class CallRecorder : DispatchProxy
        {
            public List<string> Names { get; } = new();

            public IUFeel Target { get; set; } = new StoppedUFeel();

            protected override object Invoke(MethodInfo method, object[] arguments)
            {
                Names.Add(method.Name);
                return method.Invoke(Target, arguments);
            }
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UFeel;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace GameHub.Tests
{
    public sealed class SceneTests
    {
        private const float PlaySeconds = 3f;

        private static IEnumerable<string> BuildScenes
        {
            get
            {
                for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
                {
                    string path = SceneUtility.GetScenePathByBuildIndex(i);
                    if (path.StartsWith("Assets/Hub/", StringComparison.Ordinal) || path.StartsWith("Assets/Games/", StringComparison.Ordinal))
                        yield return Path.GetFileNameWithoutExtension(path);
                }
            }
        }

        [OneTimeSetUp]
        public void TurnUFeelOff()
        {
            foreach (UFeelAPI api in Object.FindObjectsByType<UFeelAPI>(FindObjectsSortMode.None))
                Object.DestroyImmediate(api.gameObject);
        }

        [UnityTest]
        public IEnumerator RunsWithoutAnyError([ValueSource(nameof(BuildScenes))] string scene)
        {
            yield return SceneManager.LoadSceneAsync(scene);
            yield return new WaitForSecondsRealtime(PlaySeconds);

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(scene));
        }
    }
}

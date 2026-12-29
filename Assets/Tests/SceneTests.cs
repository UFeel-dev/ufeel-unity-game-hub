using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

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

        [UnityTest]
        public IEnumerator RunsWithoutAnyError([ValueSource(nameof(BuildScenes))] string scene)
        {
            yield return SceneManager.LoadSceneAsync(scene);
            yield return new WaitForSecondsRealtime(PlaySeconds);

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(scene));
        }

        // Builds leave out the fog shaders when no scene is saved with fog.
        [Test]
        public void HushIsSavedWithFog()
        {
            string scene = File.ReadAllText(Path.Combine(Application.dataPath, "Games/Mixed/Horror/Scenes/Horror.unity"));
            Assert.That(scene, Does.Contain("m_Fog: 1"));
        }
    }
}

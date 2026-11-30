using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace GameHub.Common.Editor
{
    public class VersionFile : IPreprocessBuildWithReport
    {
        private const string FileName = "VERSION";

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (!File.Exists(FileName))
                throw new BuildFailedException($"{FileName} is missing from the project root.");

            string version = File.ReadAllText(FileName).Trim();
            if (PlayerSettings.bundleVersion != version)
                PlayerSettings.bundleVersion = version;
        }
    }
}

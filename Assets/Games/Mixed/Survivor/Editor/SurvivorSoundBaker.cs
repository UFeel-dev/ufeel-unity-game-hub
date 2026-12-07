using System;
using System.IO;
using GameHub.Common.Editor;
using UnityEditor;
using UnityEngine;

namespace GameHub.Survivor.Editor
{
    public static class SurvivorSoundBaker
    {
        private const string CueFolder = "Assets/Games/Mixed/Survivor/Resources/SurvivorAudio/Cues";
        private const string MusicFolder = "Assets/Games/Mixed/Survivor/Resources/SurvivorAudio/Music";

        [MenuItem("Tools/Survivor/Bake Sounds")]
        public static void Bake()
        {
            Directory.CreateDirectory(CueFolder);
            Directory.CreateDirectory(MusicFolder);
            foreach ((string name, Func<float[]> synthesize) in SurvivorSynth.Sounds)
                GameSoundBaker.Write($"{CueFolder}/{name}.wav", synthesize(), AudioClipLoadType.DecompressOnLoad);

            foreach ((string name, Func<float[]> synthesize) in SurvivorMusicSynth.Stems)
                GameSoundBaker.Write($"{MusicFolder}/{name}.wav", synthesize(), AudioClipLoadType.CompressedInMemory);

            AssetDatabase.SaveAssets();
        }
    }
}

using System;
using System.IO;
using System.Linq;
using GameHub.Common.Editor;
using UnityEditor;
using UnityEngine;

namespace GameHub.Horror.Editor
{
    public static class HorrorSoundBaker
    {
        private const string CueFolder = "Assets/Games/Mixed/Horror/Resources/HorrorAudio/Cues";
        private const string MusicFolder = "Assets/Games/Mixed/Horror/Resources/HorrorAudio/Music";

        [MenuItem("Tools/Horror/Bake Sounds")]
        public static void Bake()
        {
            Directory.CreateDirectory(CueFolder);
            Directory.CreateDirectory(MusicFolder);
            foreach ((string name, Func<float[]> synthesize) in HorrorSynth.Sounds.Concat(HorrorSynth.Loops))
                GameSoundBaker.Write($"{CueFolder}/{name}.wav", synthesize(), AudioClipLoadType.DecompressOnLoad);

            foreach ((string name, Func<float[]> synthesize) in HorrorSynth.Stems)
                GameSoundBaker.Write($"{MusicFolder}/{name}.wav", synthesize(), AudioClipLoadType.CompressedInMemory);

            AssetDatabase.SaveAssets();
        }
    }
}

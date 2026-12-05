using System.IO;
using GameHub.Common.Synth;
using UnityEditor;
using UnityEngine;

namespace GameHub.Common.Editor
{
    public static class GameSoundBaker
    {
        private const string HorrorRoomMusic = "Assets/Common/Resources/Music/HorrorRoom.wav";

        [MenuItem("Tools/Common/Bake Sounds")]
        public static void Bake()
        {
            foreach (SynthSound sound in SynthCatalog.All)
            {
                string folder = Folder(sound.Group);
                if (folder == null)
                    continue;

                Directory.CreateDirectory(folder);
                Write($"{folder}/{sound.Name}.wav", sound.Synthesize(), sound.Group == SynthGroup.Music ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad);
            }

            Write(HorrorRoomMusic, GameSynth.HorrorMusic(), AudioClipLoadType.CompressedInMemory);
            AssetDatabase.SaveAssets();
        }

        public static void Write(string path, float[] samples, AudioClipLoadType loadType)
        {
            ProceduralAudio.WriteWav(path, samples);
            AssetDatabase.ImportAsset(path);

            AudioImporter importer = (AudioImporter)AssetImporter.GetAtPath(path);
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            settings.loadType = loadType;
            settings.compressionFormat = loadType == AudioClipLoadType.DecompressOnLoad ? AudioCompressionFormat.PCM : AudioCompressionFormat.Vorbis;
            settings.preloadAudioData = true;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }

        private static string Folder(SynthGroup group) => group switch
        {
            SynthGroup.Cue => "Assets/Common/Resources/Audio/Cues",
            SynthGroup.Music => "Assets/Common/Resources/Music",
            SynthGroup.DefaultStep => "Assets/Common/Resources/Audio/Steps/Default",
            SynthGroup.MazeStep => "Assets/Common/Resources/Audio/Steps/Maze",
            SynthGroup.EscapeRoom => "Assets/Games/SpeechToText/EscapeRoom/Audio",
            _ => null,
        };
    }
}

using System.Collections.Generic;

namespace GameHub.Survivor
{
    public sealed record SurvivorSong(
        string Name,
        float Tempo,
        IReadOnlyList<IReadOnlyList<float>> Chords,
        IReadOnlyList<float> Roots,
        IReadOnlyList<int> Arpeggio,
        IReadOnlyList<int> Ostinato,
        SurvivorDrumStyle Drums,
        int Seed,
        float ArpeggioOctave = 2f,
        float PluckDecay = 14f,
        int ShakerEvery = 1);
}

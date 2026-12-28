using System;
using System.Collections.Generic;
using System.Linq;
using GameHub.Common;
using GameHub.Common.Synth;
using UnityEngine;

namespace GameHub.RhythmGame
{
    public sealed class RhythmGameManager : MonoBehaviour, IRhythmHost
    {
        [Header("Songs")]
        [SerializeField] private RhythmSongLibrary library;

        private readonly Dictionary<SongInfo, AudioClip> clips = new();
        private readonly PointerInput mouse = new();

        private AudioClip beepClip;
        private AudioClip flatlineClip;
        private AudioClip clickClip;
        private AudioSource effects;
        private BackdropView backdrop;
        private KeyBar? keyBar;
        private RhythmFlow flow;

        public IUiLayers Layers { get; private set; }

        public IKeyBar KeyBar => keyBar ??= new KeyBar(UiKit.Shared, UiCanvas.Create("RhythmStage", transform, UiCanvas.FullScreenGameOrder));

        public IPointer Mouse => mouse;

        public ISongAudio Music { get; private set; }

        public IPreviewAudio Preview { get; private set; }

        public IMetronome Metronome { get; private set; }

        public ILaneKeys LaneKeys { get; } = new LaneKeys();

        public ISongSamples Samples(SongInfo song) => new SongSamples(clips[song]);

        public void Beep(float pitch, float volume)
        {
            effects.pitch = pitch;
            effects.PlayOneShot(beepClip, volume);
        }

        public void Flatline(float volume)
        {
            effects.pitch = 1f;
            effects.PlayOneShot(flatlineClip, volume);
        }

        public void ShowCursor(bool visible) => PointerInput.ShowCursor(visible);

        public void PaintBackdrop(Rgba shade, Rgba vignette, Rgba flash) => backdrop.Paint(shade, vignette, flash);

        private void Awake()
        {
            beepClip = CreateClip("Beep", RhythmTones.Beep());
            flatlineClip = CreateClip("Flatline", RhythmTones.Flatline());
            clickClip = CreateClip("Click", RhythmTones.Click());
            effects = CreateSource("Effects", AudioChannel.Effects);
            backdrop = new BackdropView(UiCanvas.Create("RhythmBackdrop", transform, UiCanvas.GameOrder - 2), UiKit.Shared.Sprites);
            Layers = new UnityUiLayers(UiKit.Shared, transform);
            Music = new MusicPlayer(CreateSource("Music", AudioChannel.Music), clips);
            Preview = new PreviewPlayer(CreateSource("Preview", AudioChannel.Music), clips);
            Metronome = new Metronome(clickClip, CreateSource("Click A", AudioChannel.Effects), CreateSource("Click B", AudioChannel.Effects));
            GamePause.UseCustomPause(OnFocusLost);
        }

        private void Start()
        {
            IEnumerable<RhythmSong> songs = library != null ? library.Songs : Array.Empty<RhythmSong>();
            flow = new RhythmFlow(this, songs.Select(ToShared).ToList());
        }

        private void Update()
        {
            mouse.Tick();
            flow.Tick(Time.unscaledDeltaTime);
        }

        private void OnDestroy()
        {
            GamePause.ReleaseCustomPause(OnFocusLost);
            Destroy(beepClip);
            Destroy(flatlineClip);
            Destroy(clickClip);
        }

        private static AudioClip CreateClip(string clipName, float[] samples)
        {
            AudioClip clip = AudioClip.Create(clipName, samples.Length, 1, ProceduralAudio.Rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void OnFocusLost() => flow?.LoseFocus();

        private SongInfo ToShared(RhythmSong song)
        {
            AudioClip? clip = song.Clip;
            SongInfo info = new(song.Id, song.Title, song.Artist, clip != null ? clip.length : 0d)
            {
                Bpm = song.Bpm,
                FirstBeatOffset = song.FirstBeatOffset,
                PreviewStart = song.PreviewStart,
            };
            if (clip != null)
                clips.Add(info, clip);
            return info;
        }

        private AudioSource CreateSource(string sourceName, AudioChannel channel)
        {
            GameObject holder = new(sourceName);
            holder.transform.SetParent(transform, false);
            AudioSource source = holder.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0f;
            GameAudio.Route(source, channel);
            return source;
        }
    }
}

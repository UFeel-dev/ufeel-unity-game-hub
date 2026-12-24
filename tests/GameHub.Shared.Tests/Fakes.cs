using System.Diagnostics.CodeAnalysis;
using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Shared.Tests;

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class HubServicesCollection
{
    public const string Name = "HubServices";
}

public sealed class FakeServices
{
    public FakeServices()
    {
        HubServices.Install(Preferences, Clock, new ConsoleLog(), UFeel, Sounds, Keys, Display, Flow);
        HandControl.Reset();
    }

    public MemoryPreferences Preferences { get; } = new();

    public FakeClock Clock { get; } = new();

    public FakeUFeel UFeel { get; } = new();

    public FakeSounds Sounds { get; } = new();

    public FakeKeys Keys { get; } = new();

    public FakeDisplay Display { get; } = new();

    public FakeFlow Flow { get; } = new();
}

public sealed class FakeFlow : IHubFlow
{
    public Action? HubLoading { get; set; }

    public string LoadedScene => string.Empty;

    public void LoadHub() => HubLoading?.Invoke();

    public void Quit()
    {
    }
}

public sealed class FakeClock : IGameClock
{
    public float UnscaledTime { get; set; }

    public float ScaledTime { get; set; }

    public long Frame { get; set; }

    public float TimeScale { get; set; } = 1f;
}

public sealed class FakeSounds : IHubSounds
{
    public List<SoundCue> Played { get; } = new();

    public (float Master, float Music, float Effects) Volumes { get; private set; }

    public void Play(SoundCue cue) => Played.Add(cue);

    public void SetVolumes(float master, float music, float effects) => Volumes = (master, music, effects);
}

public sealed class FakeDisplay : IHubDisplay
{
    public bool IsFullscreen { get; set; }

    public (bool Fullscreen, bool VSync)? Applied { get; private set; }

    public void Apply(bool fullscreen, bool vsync) => Applied = (fullscreen, vsync);
}

public sealed class FakeKeys : IHubKeys
{
    public HashSet<MenuKey> Down { get; } = new();

    public bool IsCapturing { get; set; }

    bool IHubKeys.Down(KeyAction action) => false;

    public bool Held(KeyAction action) => false;

    public bool UsesGamepad => false;

    public PadStyle PadStyle => PadStyle.Xbox;

    public string Label(KeyAction action) => action.ToString();

    public string KeyLabel(KeyAction action) => action.ToString();

    public string PadLabel(KeyAction action) => string.Empty;

    bool IHubKeys.Down(MenuKey key) => Down.Contains(key);

    public bool Held(MenuKey key) => Down.Contains(key);

    public bool LetterDown(char letter) => false;

    public string TypedText { get; set; } = string.Empty;

    public KeyBindResult? BindPressedKey(KeyAction action) => null;

    public void ResetBindings()
    {
    }
}

public sealed class FakeUFeel : IUFeel
{
    private TaskCompletionSource<EyeTrackingCalibrationResult>? eyeTrackingCalibration;
    private TaskCompletionSource<EmotionCalibrationResult>? emotionCalibration;
    private TaskCompletionSource<uint>? remembering;

    public bool IsAvailable { get; set; } = true;

    public string? StartError { get; set; }

    public string? DemoVideo { get; set; }

    public UFeelStatus FrameStatus { get; set; }

    public string? StatusMessage { get; set; }

    public UFeelSnapshot? Latest => null;

    public EmotionResult Emotions { get; set; } = EmotionResult.Unavailable(EmotionStatus.FaceUnavailable);

    public bool IsEmotionCalibrated => false;

    public bool IsEmotionCalibrating => emotionCalibration is { Task.IsCompleted: false };

    public bool IsEmotionInUse => false;

    public EyeTrackingResult EyeTracking { get; set; } = UFeelSnapshot.Initial.EyeTracking;

    public bool IsEyeTrackingCalibrated => false;

    public bool IsEyeTrackingCalibrating => eyeTrackingCalibration is { Task.IsCompleted: false };

    public bool IsEyeTrackingInUse => false;

    public HandTrackingResult HandTracking { get; set; } = UFeelSnapshot.Initial.HandTracking;

    public BodyTrackingResult BodyTracking { get; set; } = UFeelSnapshot.Initial.BodyTracking;

    public bool IsPlayerRecognitionSupported { get; set; } = true;

    public bool IsPlayerRecognitionEnabled { get; set; }

    public bool CanChangePlayer { get; set; }

    public FaceRecognitionResult PlayerRecognition { get; set; } = UFeelSnapshot.Initial.FaceRecognition;

    public uint PlayerId { get; private set; }

    public IReadOnlyList<uint> Players { get; set; } = Array.Empty<uint>();

    public bool IsRememberingPlayer => remembering is { Task.IsCompleted: false };

    public Dictionary<uint, string> PlayerNames { get; } = new();

    public bool CanWriteFiles { get; set; } = true;

    public bool IsSpeechRunning { get; set; }

    public string? Speech { get; set; }

    public string? SelectedMicrophoneId => null;

    public SpeechLanguage SpeechLanguage { get; set; }

    public uint HeartRate { get; set; }

    public float? HeartRateVariability { get; set; }

    public float? HeartRateStress { get; set; }

    public string PairingCode { get; set; } = "4821";

    public string? SelectedCameraId => null;

    public bool IsHighResolution => false;

    public float CameraBrightness => -1f;

    public (int Width, int Height)? CameraFrameSize { get; set; }

    public bool IsCapturingCamera { get; set; }

    public PerformanceMode Performance { get; set; }

    public bool HasConsent => true;

    public Dictionary<DetectionType, FeatureTiming> Timings { get; } = new();

    public event Action<uint>? PlayerChanged;

    public event Action? MicrophonesChanged
    {
        add { }
        remove { }
    }

    public event Action? SpeechLanguageChanged;

    public FeatureTiming Timing(DetectionType feature) => Timings.TryGetValue(feature, out FeatureTiming timing) ? timing : default;

    public void CorrectEyeTrackingDrift(float x, float y)
    {
    }

    public Task<EyeTrackingCalibrationResult> CalibrateEyeTrackingAsync(IEyeTrackingCalibrationPresenter presenter)
    {
        eyeTrackingCalibration = new TaskCompletionSource<EyeTrackingCalibrationResult>();
        return eyeTrackingCalibration.Task;
    }

    public void CancelEyeTrackingCalibration() => eyeTrackingCalibration?.TrySetResult(EyeTrackingCalibrationResult.Cancel());

    public Task<EmotionCalibrationResult> CalibrateEmotionsAsync(IEmotionCalibrationPresenter presenter)
    {
        emotionCalibration = new TaskCompletionSource<EmotionCalibrationResult>();
        return emotionCalibration.Task;
    }

    public void CancelEmotionCalibration() => emotionCalibration?.TrySetResult(EmotionCalibrationResult.Cancel());

    public Task<bool> ResetEmotionCalibrationAsync() => Task.FromResult(true);

    public Task<uint> RememberPlayerAsync()
    {
        remembering = new TaskCompletionSource<uint>();
        return remembering.Task;
    }

    public void CancelRememberingPlayer() => remembering?.TrySetResult(0);

    public void FinishRemembering(uint player)
    {
        Players = Players.Append(player).ToArray();
        remembering!.SetResult(player);
        ChangePlayer(player);
    }

    public void ChangePlayer(uint player)
    {
        PlayerId = player;
        PlayerChanged?.Invoke(player);
    }

    public string? PlayerName(uint player) => PlayerNames.GetValueOrDefault(player);

    public bool RenamePlayer(uint player, string name)
    {
        if (CanWriteFiles)
            PlayerNames[player] = name;
        return CanWriteFiles;
    }

    public Task<bool> ForgetPlayerAsync(uint player)
    {
        PlayerNames.Remove(player);
        Players = Players.Where(other => other != player).ToArray();
        return Task.FromResult(CanWriteFiles);
    }

    public Task<bool> ForgetEveryPlayerAsync()
    {
        Players = Array.Empty<uint>();
        return Task.FromResult(CanWriteFiles);
    }

    public void StartSpeech()
    {
    }

    public void StopSpeech()
    {
    }

    public Task<IReadOnlyList<MicrophoneDevice>> GetMicrophonesAsync() => Task.FromResult<IReadOnlyList<MicrophoneDevice>>(Array.Empty<MicrophoneDevice>());

    public Task<bool> SelectMicrophoneAsync(string? id) => Task.FromResult(true);

    public Task<bool> SetSpeechLanguageAsync(SpeechLanguage language)
    {
        SpeechLanguage = language;
        return Task.FromResult(true);
    }

    public Queue<SpeechUtterance> Utterances { get; } = new();

    public SpeechEndpointer? Endpointer { get; private set; }

    public bool TryDequeueSpeechUtterance([NotNullWhen(true)] out SpeechUtterance? utterance) =>
        Utterances.TryDequeue(out utterance);

    public void ClearSpeechUtterances() => Utterances.Clear();

    public void SetSpeechEndpointer(SpeechEndpointer endpointer) => Endpointer = endpointer;

    public IReadOnlyList<string> Vocabulary { get; private set; } = Array.Empty<string>();

    public void SetSpeechVocabulary(IReadOnlyList<string> phrases) => Vocabulary = phrases;

    public void ClearSpeechVocabulary() => Vocabulary = Array.Empty<string>();

    public void RaiseSpeechLanguageChanged() => SpeechLanguageChanged?.Invoke();

    public Task<bool> IsSpeechWordKnownAsync(string word) => Task.FromResult(true);

    public string RenewPairingCode() => PairingCode;

    public Task<IReadOnlyList<CameraDevice>> GetCamerasAsync() => Task.FromResult<IReadOnlyList<CameraDevice>>(Array.Empty<CameraDevice>());

    public Task<bool> SelectCameraAsync(string? id, bool highResolution) => Task.FromResult(true);

    public void GiveConsent()
    {
    }

    public void WithdrawConsent()
    {
    }
}

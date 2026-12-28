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
        HubServices.Install(Preferences, Clock, Log, UFeel, Sounds, Keys, Display, Flow);
        HandControl.Reset();
        UiFocus.Reset();
    }

    public MemoryPreferences Preferences { get; } = new();

    public FakeClock Clock { get; } = new();

    public FakeLog Log { get; } = new();

    public FakeUFeel UFeel { get; } = new();

    public FakeSounds Sounds { get; } = new();

    public FakeKeys Keys { get; } = new();

    public FakeDisplay Display { get; } = new();

    public FakeFlow Flow { get; } = new();
}

public sealed class FakeLog : IHubLog
{
    public List<string> Failures { get; } = new();

    public List<string> Warnings { get; } = new();

    public void Info(string message) => Console.WriteLine(message);

    public void Warning(string message) => Warnings.Add(message);

    public void Failure(string message) => Failures.Add(message);

    public void Exception(Exception exception) => Failures.Add(exception.Message);
}

public sealed class FakeFlow : IHubFlow
{
    public Action? HubLoading { get; set; }

    public string LoadedScene { get; set; } = string.Empty;

    public bool HasQuit { get; private set; }

    public void LoadHub() => HubLoading?.Invoke();

    public void Quit() => HasQuit = true;
}

public sealed class FakeClock : IGameClock
{
    private static long lastStart;

    public float UnscaledTime { get; set; }

    public float ScaledTime { get; set; }

    public long Frame { get; set; } = Interlocked.Add(ref lastStart, 1_000_000);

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

    public HashSet<KeyAction> Actions { get; } = new();

    public HashSet<KeyAction> HeldActions { get; } = new();

    public HashSet<char> Letters { get; } = new();

    public bool IsCapturing { get; set; }

    public bool UsesGamepad { get; set; }

    public PadStyle PadStyle { get; set; }

    public Dictionary<KeyAction, string> PadLabels { get; } = new();

    public KeyBindResult? NextBinding { get; set; }

    public int Resets { get; private set; }

    public string TypedText { get; set; } = string.Empty;

    bool IHubKeys.Down(KeyAction action) => Actions.Contains(action);

    public bool Held(KeyAction action) => HeldActions.Contains(action);

    public string Label(KeyAction action) => action.ToString();

    public string KeyLabel(KeyAction action) => action.ToString();

    public string PadLabel(KeyAction action) => PadLabels.GetValueOrDefault(action, string.Empty);

    bool IHubKeys.Down(MenuKey key) => Down.Contains(key);

    public bool Held(MenuKey key) => Down.Contains(key);

    public bool LetterDown(char letter) => Letters.Contains(letter);

    public KeyBindResult? BindPressedKey(KeyAction action) => NextBinding;

    public void ResetBindings() => Resets++;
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

    public UFeelSnapshot? Latest { get; set; }

    public EmotionResult Emotions { get; set; } = EmotionResult.Unavailable(EmotionStatus.FaceUnavailable);

    public bool IsEmotionCalibrated { get; set; }

    public bool IsEmotionCalibrating => emotionCalibration is { Task.IsCompleted: false };

    public bool IsEmotionInUse { get; set; }

    public EyeTrackingResult EyeTracking { get; set; } = UFeelSnapshot.Initial.EyeTracking;

    public bool IsEyeTrackingCalibrated { get; set; }

    public bool IsEyeTrackingCalibrating => eyeTrackingCalibration is { Task.IsCompleted: false };

    public bool IsEyeTrackingInUse { get; set; }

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

    public string? SelectedMicrophoneId { get; set; }

    public SpeechLanguage SpeechLanguage { get; set; }

    public uint HeartRate { get; set; }

    public float? HeartRateVariability { get; set; }

    public float? HeartRateStress { get; set; }

    public string PairingCode { get; set; } = "4821";

    public string? SelectedCameraId { get; set; }

    public bool IsHighResolution { get; set; }

    public float CameraBrightness { get; set; } = -1f;

    public (int Width, int Height)? CameraFrameSize { get; set; }

    public bool IsCapturingCamera { get; set; }

    public PerformanceMode Performance { get; set; }

    public bool HasConsent { get; set; } = true;

    public Dictionary<DetectionType, FeatureTiming> Timings { get; } = new();

    public event Action<uint>? PlayerChanged;

    public event Action? MicrophonesChanged;

    public event Action? SpeechLanguageChanged;

    public FeatureTiming Timing(DetectionType feature) => Timings.TryGetValue(feature, out FeatureTiming timing) ? timing : default;

    public List<(float X, float Y)> DriftCorrections { get; } = new();

    public IEyeTrackingCalibrationPresenter? EyeTrackingPresenter { get; private set; }

    public IEmotionCalibrationPresenter? EmotionPresenter { get; private set; }

    public Exception? CalibrationError { get; set; }

    public bool EmotionResetWorks { get; set; } = true;

    public void CorrectEyeTrackingDrift(float x, float y) => DriftCorrections.Add((x, y));

    public void FinishEyeTrackingCalibration(EyeTrackingCalibrationResult result) => eyeTrackingCalibration!.SetResult(result);

    public void FinishEmotionCalibration(EmotionCalibrationResult result) => emotionCalibration!.SetResult(result);

    public Task<EyeTrackingCalibrationResult> CalibrateEyeTrackingAsync(IEyeTrackingCalibrationPresenter presenter)
    {
        EyeTrackingPresenter = presenter;
        if (CalibrationError != null)
            return Task.FromException<EyeTrackingCalibrationResult>(CalibrationError);

        eyeTrackingCalibration = new TaskCompletionSource<EyeTrackingCalibrationResult>();
        return eyeTrackingCalibration.Task;
    }

    public void CancelEyeTrackingCalibration() => eyeTrackingCalibration?.TrySetResult(EyeTrackingCalibrationResult.Cancel());

    public Task<EmotionCalibrationResult> CalibrateEmotionsAsync(IEmotionCalibrationPresenter presenter)
    {
        EmotionPresenter = presenter;
        if (CalibrationError != null)
            return Task.FromException<EmotionCalibrationResult>(CalibrationError);

        emotionCalibration = new TaskCompletionSource<EmotionCalibrationResult>();
        return emotionCalibration.Task;
    }

    public void CancelEmotionCalibration() => emotionCalibration?.TrySetResult(EmotionCalibrationResult.Cancel());

    public Task<bool> ResetEmotionCalibrationAsync()
    {
        if (CalibrationError != null)
            return Task.FromException<bool>(CalibrationError);

        IsEmotionCalibrated = false;
        return Task.FromResult(EmotionResetWorks);
    }

    public void FailRemembering(Exception exception) => remembering!.SetException(exception);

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

    public Func<Task<IReadOnlyList<MicrophoneDevice>>> Microphones { get; set; } = () => Task.FromResult<IReadOnlyList<MicrophoneDevice>>(Array.Empty<MicrophoneDevice>());

    public Func<Task<IReadOnlyList<CameraDevice>>> Cameras { get; set; } = () => Task.FromResult<IReadOnlyList<CameraDevice>>(Array.Empty<CameraDevice>());

    public Func<Task<bool>> Selection { get; set; } = () => Task.FromResult(true);

    public Task<bool>? LanguageLoading { get; set; }

    public void StartSpeech() => IsSpeechRunning = true;

    public void StopSpeech() => IsSpeechRunning = false;

    public void RaiseMicrophonesChanged() => MicrophonesChanged?.Invoke();

    public Task<IReadOnlyList<MicrophoneDevice>> GetMicrophonesAsync() => Microphones();

    public async Task<bool> SelectMicrophoneAsync(string? id)
    {
        bool selected = await Selection();
        if (selected)
            SelectedMicrophoneId = id;
        return selected;
    }

    public Task<bool> SetSpeechLanguageAsync(SpeechLanguage language)
    {
        bool changed = language != SpeechLanguage;
        SpeechLanguage = language;
        if (changed)
            SpeechLanguageChanged?.Invoke();

        return LanguageLoading ?? Task.FromResult(true);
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

    public HashSet<string> UnknownWords { get; } = new();

    public Task<bool> IsSpeechWordKnownAsync(string word) => Task.FromResult(!UnknownWords.Contains(word));

    public string RenewPairingCode() => PairingCode = "9035";

    public Task<IReadOnlyList<CameraDevice>> GetCamerasAsync() => Cameras();

    public async Task<bool> SelectCameraAsync(string? id, bool highResolution)
    {
        bool selected = await Selection();
        if (selected)
            (SelectedCameraId, IsHighResolution) = (id, highResolution);
        return selected;
    }

    public void GiveConsent() => HasConsent = true;

    public void WithdrawConsent() => HasConsent = false;
}

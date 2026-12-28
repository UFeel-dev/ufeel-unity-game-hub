using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using UFeel;

namespace GameHub.Platform
{
    /// <summary>UFeel before the engine installs its own: every feature reports no result.</summary>
    public sealed class StoppedUFeel : IUFeel
    {
        public bool IsAvailable => false;

        public string? StartError => null;

        public string? DemoVideo => null;

        public UFeelStatus FrameStatus => UFeelStatus.InvalidFrame;

        public string? StatusMessage => null;

        public UFeelSnapshot? Latest => null;

        public EmotionResult Emotions => UFeelSnapshot.Initial.Emotions;

        public bool IsEmotionCalibrated => false;

        public bool IsEmotionCalibrating => false;

        public bool IsEmotionInUse => false;

        public EyeTrackingResult EyeTracking => UFeelSnapshot.Initial.EyeTracking;

        public bool IsEyeTrackingCalibrated => false;

        public bool IsEyeTrackingCalibrating => false;

        public bool IsEyeTrackingInUse => false;

        public HandTrackingResult HandTracking => UFeelSnapshot.Initial.HandTracking;

        public BodyTrackingResult BodyTracking => UFeelSnapshot.Initial.BodyTracking;

        public bool IsPlayerRecognitionSupported => false;

        public bool IsPlayerRecognitionEnabled { get; set; }

        public bool CanChangePlayer { get; set; }

        public FaceRecognitionResult PlayerRecognition => UFeelSnapshot.Initial.FaceRecognition;

        public uint PlayerId => 0;

        public IReadOnlyList<uint> Players => Array.Empty<uint>();

        public bool IsRememberingPlayer => false;

        public bool IsSpeechRunning => false;

        public string? Speech => null;

        public string? SelectedMicrophoneId => null;

        public SpeechLanguage SpeechLanguage => SpeechLanguage.French;

        public uint HeartRate => 0;

        public float? HeartRateVariability => null;

        public float? HeartRateStress => null;

        public string PairingCode => string.Empty;

        public string? SelectedCameraId => null;

        public bool IsHighResolution => false;

        public float CameraBrightness => -1f;

        public (int Width, int Height)? CameraFrameSize => null;

        public bool IsCapturingCamera { get; set; }

        public PerformanceMode Performance { get; set; }

        public bool HasConsent => false;

        public event Action<uint>? PlayerChanged
        {
            add { }
            remove { }
        }

        public event Action? MicrophonesChanged
        {
            add { }
            remove { }
        }

        public event Action? SpeechLanguageChanged
        {
            add { }
            remove { }
        }

        public FeatureTiming Timing(DetectionType feature) => default;

        public void CorrectEyeTrackingDrift(float x, float y)
        {
        }

        public Task<EyeTrackingCalibrationResult> CalibrateEyeTrackingAsync(IEyeTrackingCalibrationPresenter presenter) =>
            Task.FromException<EyeTrackingCalibrationResult>(new InvalidOperationException("UFeel is not running."));

        public void CancelEyeTrackingCalibration()
        {
        }

        public Task<EmotionCalibrationResult> CalibrateEmotionsAsync(IEmotionCalibrationPresenter presenter) =>
            Task.FromException<EmotionCalibrationResult>(new InvalidOperationException("UFeel is not running."));

        public void CancelEmotionCalibration()
        {
        }

        public Task<bool> ResetEmotionCalibrationAsync() => Task.FromResult(false);

        public Task<uint> RememberPlayerAsync() => Task.FromResult(0u);

        public void CancelRememberingPlayer()
        {
        }

        public string? PlayerName(uint player) => null;

        public bool RenamePlayer(uint player, string name) => false;

        public Task<bool> ForgetPlayerAsync(uint player) => Task.FromResult(false);

        public Task<bool> ForgetEveryPlayerAsync() => Task.FromResult(false);

        public void StartSpeech()
        {
        }

        public void StopSpeech()
        {
        }

        public Task<IReadOnlyList<MicrophoneDevice>> GetMicrophonesAsync() => Task.FromResult<IReadOnlyList<MicrophoneDevice>>(Array.Empty<MicrophoneDevice>());

        public Task<bool> SelectMicrophoneAsync(string? id) => Task.FromResult(false);

        public Task<bool> SetSpeechLanguageAsync(SpeechLanguage language) => Task.FromResult(false);

        public bool TryDequeueSpeechUtterance([NotNullWhen(true)] out SpeechUtterance? utterance)
        {
            utterance = null;
            return false;
        }

        public void ClearSpeechUtterances()
        {
        }

        public void SetSpeechEndpointer(SpeechEndpointer endpointer)
        {
        }

        public void SetSpeechVocabulary(IReadOnlyList<string> phrases)
        {
        }

        public void ClearSpeechVocabulary()
        {
        }

        public Task<bool> IsSpeechWordKnownAsync(string word) => Task.FromResult(false);

        public string RenewPairingCode() => string.Empty;

        public Task<IReadOnlyList<CameraDevice>> GetCamerasAsync() => Task.FromResult<IReadOnlyList<CameraDevice>>(Array.Empty<CameraDevice>());

        public Task<bool> SelectCameraAsync(string? id, bool highResolution) => Task.FromResult(false);

        public void GiveConsent()
        {
        }

        public void WithdrawConsent()
        {
        }
    }
}

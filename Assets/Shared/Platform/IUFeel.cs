using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using UFeel;

namespace GameHub.Platform
{
    // Reading a result keeps its feature running.
    public interface IUFeel
    {
        bool IsAvailable { get; }

        string? StartError { get; }

        string? DemoVideo { get; }

        UFeelStatus FrameStatus { get; }

        string? StatusMessage { get; }

        // Does not keep any feature running.
        UFeelSnapshot? Latest { get; }

        EmotionResult Emotions { get; }

        bool IsEmotionCalibrated { get; }

        bool IsEmotionCalibrating { get; }

        bool IsEmotionInUse { get; }

        EyeTrackingResult EyeTracking { get; }

        bool IsEyeTrackingCalibrated { get; }

        bool IsEyeTrackingCalibrating { get; }

        bool IsEyeTrackingInUse { get; }

        HandTrackingResult HandTracking { get; }

        BodyTrackingResult BodyTracking { get; }

        bool IsPlayerRecognitionSupported { get; }

        bool IsPlayerRecognitionEnabled { get; set; }

        bool CanChangePlayer { get; set; }

        FaceRecognitionResult PlayerRecognition { get; }

        uint PlayerId { get; }

        IReadOnlyList<uint> Players { get; }

        bool IsRememberingPlayer { get; }

        bool IsSpeechRunning { get; }

        string? Speech { get; }

        string? SelectedMicrophoneId { get; }

        SpeechLanguage SpeechLanguage { get; }

        uint HeartRate { get; }

        float? HeartRateVariability { get; }

        float? HeartRateStress { get; }

        string PairingCode { get; }

        string? SelectedCameraId { get; }

        bool IsHighResolution { get; }

        float CameraBrightness { get; }

        // Updated only while IsCapturingCamera is true.
        (int Width, int Height)? CameraFrameSize { get; }

        bool IsCapturingCamera { get; set; }

        PerformanceMode Performance { get; set; }

        bool HasConsent { get; }

        event Action<uint>? PlayerChanged;

        event Action? MicrophonesChanged;

        event Action? SpeechLanguageChanged;

        FeatureTiming Timing(DetectionType feature);

        void CorrectEyeTrackingDrift(float x, float y);

        Task<EyeTrackingCalibrationResult> CalibrateEyeTrackingAsync(IEyeTrackingCalibrationPresenter presenter);

        void CancelEyeTrackingCalibration();

        Task<EmotionCalibrationResult> CalibrateEmotionsAsync(IEmotionCalibrationPresenter presenter);

        void CancelEmotionCalibration();

        // False when the profile could not be deleted. The calibration is reset either way.
        Task<bool> ResetEmotionCalibrationAsync();

        Task<uint> RememberPlayerAsync();

        void CancelRememberingPlayer();

        string? PlayerName(uint player);

        bool RenamePlayer(uint player, string name);

        Task<bool> ForgetPlayerAsync(uint player);

        Task<bool> ForgetEveryPlayerAsync();

        void StartSpeech();

        void StopSpeech();

        Task<IReadOnlyList<MicrophoneDevice>> GetMicrophonesAsync();

        Task<bool> SelectMicrophoneAsync(string? id);

        Task<bool> SetSpeechLanguageAsync(SpeechLanguage language);

        bool TryDequeueSpeechUtterance([NotNullWhen(true)] out SpeechUtterance? utterance);

        void ClearSpeechUtterances();

        void SetSpeechEndpointer(SpeechEndpointer endpointer);

        void SetSpeechVocabulary(IReadOnlyList<string> phrases);

        void ClearSpeechVocabulary();

        // Expects a lowercase word.
        Task<bool> IsSpeechWordKnownAsync(string word);

        string RenewPairingCode();

        Task<IReadOnlyList<CameraDevice>> GetCamerasAsync();

        Task<bool> SelectCameraAsync(string? id, bool highResolution);

        void GiveConsent();

        void WithdrawConsent();
    }
}

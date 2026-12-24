using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using UFeel;

namespace GameHub.Platform
{
    /// <summary>The engine's UFeelAPI. Reading a result keeps its feature running.</summary>
    public interface IUFeel
    {
        bool IsAvailable { get; }

        string? StartError { get; }

        string? DemoVideo { get; }

        UFeelStatus FrameStatus { get; }

        string? StatusMessage { get; }

        /// <summary>Gets the newest snapshot without keeping any feature running, null while UFeel is stopped.</summary>
        UFeelSnapshot? Latest { get; }

        EmotionResult Emotions { get; }

        bool IsEmotionCalibrated { get; }

        bool IsEmotionCalibrating { get; }

        /// <summary>Gets whether a game read the emotions in the last seconds.</summary>
        bool IsEmotionInUse { get; }

        EyeTrackingResult EyeTracking { get; }

        bool IsEyeTrackingCalibrated { get; }

        bool IsEyeTrackingCalibrating { get; }

        /// <summary>Gets whether a game read the eye tracking in the last seconds.</summary>
        bool IsEyeTrackingInUse { get; }

        HandTrackingResult HandTracking { get; }

        BodyTrackingResult BodyTracking { get; }

        bool IsPlayerRecognitionSupported { get; }

        /// <summary>Gets or sets whether remembered players are recognized. Off by default, saved for the next start.</summary>
        bool IsPlayerRecognitionEnabled { get; set; }

        /// <summary>Gets or sets whether recognizing another player may change the calibrations now.</summary>
        bool CanChangePlayer { get; set; }

        FaceRecognitionResult PlayerRecognition { get; }

        /// <summary>Gets the player whose calibrations are used, 0 for the shared ones.</summary>
        uint PlayerId { get; }

        IReadOnlyList<uint> Players { get; }

        bool IsRememberingPlayer { get; }

        bool IsSpeechRunning { get; }

        /// <summary>Gets the recognized text, null while speech detection is stopped.</summary>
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

        /// <summary>Gets the size of the frames the camera delivers, which can differ from the requested one.</summary>
        /// <remarks>Updated while <see cref="IsCapturingCamera"/> is true.</remarks>
        (int Width, int Height)? CameraFrameSize { get; }

        /// <summary>Gets or sets whether the camera frames are copied for display.</summary>
        bool IsCapturingCamera { get; set; }

        PerformanceMode Performance { get; set; }

        bool HasConsent { get; }

        /// <summary>Raised when another player is recognized, with 0 for somebody who is not remembered.</summary>
        event Action<uint>? PlayerChanged;

        event Action? MicrophonesChanged;

        event Action? SpeechLanguageChanged;

        FeatureTiming Timing(DetectionType feature);

        void CorrectEyeTrackingDrift(float x, float y);

        Task<EyeTrackingCalibrationResult> CalibrateEyeTrackingAsync(IEyeTrackingCalibrationPresenter presenter);

        void CancelEyeTrackingCalibration();

        Task<EmotionCalibrationResult> CalibrateEmotionsAsync(IEmotionCalibrationPresenter presenter);

        void CancelEmotionCalibration();

        /// <summary>Returns false when the calibration was reset but its profile could not be deleted.</summary>
        Task<bool> ResetEmotionCalibrationAsync();

        /// <summary>Records the closest face, 0 when cancelled.</summary>
        Task<uint> RememberPlayerAsync();

        void CancelRememberingPlayer();

        /// <summary>Gets the name given to this player, null without one.</summary>
        string? PlayerName(uint player);

        /// <summary>An empty name removes it. Returns false when the file could not be changed.</summary>
        bool RenamePlayer(uint player, string name);

        /// <summary>Returns false when a file could not be changed.</summary>
        Task<bool> ForgetPlayerAsync(uint player);

        /// <summary>Returns false when a file could not be removed.</summary>
        Task<bool> ForgetEveryPlayerAsync();

        void StartSpeech();

        void StopSpeech();

        Task<IReadOnlyList<MicrophoneDevice>> GetMicrophonesAsync();

        Task<bool> SelectMicrophoneAsync(string? id);

        /// <summary>Loads the speech model of the language, false when it is missing or failed to load.</summary>
        Task<bool> SetSpeechLanguageAsync(SpeechLanguage language);

        bool TryDequeueSpeechUtterance([NotNullWhen(true)] out SpeechUtterance? utterance);

        void ClearSpeechUtterances();

        void SetSpeechEndpointer(SpeechEndpointer endpointer);

        void SetSpeechVocabulary(IReadOnlyList<string> phrases);

        void ClearSpeechVocabulary();

        /// <summary>Expects a lowercase word.</summary>
        Task<bool> IsSpeechWordKnownAsync(string word);

        string RenewPairingCode();

        Task<IReadOnlyList<CameraDevice>> GetCamerasAsync();

        Task<bool> SelectCameraAsync(string? id, bool highResolution);

        void GiveConsent();

        void WithdrawConsent();
    }
}

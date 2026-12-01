using System.Collections.Generic;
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

        EyeTrackingResult EyeTracking { get; }

        bool IsEyeTrackingCalibrated { get; }

        bool IsSpeechRunning { get; }

        /// <summary>Gets the recognized text, null while speech detection is stopped.</summary>
        string? Speech { get; }

        string? SelectedMicrophoneId { get; }

        uint HeartRate { get; }

        float? HeartRateVariability { get; }

        string PairingCode { get; }

        string? SelectedCameraId { get; }

        bool IsHighResolution { get; }

        float CameraBrightness { get; }

        bool HasConsent { get; }

        FeatureTiming Timing(DetectionType feature);

        void CorrectEyeTrackingDrift(float x, float y);

        void StartSpeech();

        void StopSpeech();

        Task<IReadOnlyList<MicrophoneDevice>> GetMicrophonesAsync();

        Task<bool> SelectMicrophoneAsync(string? id);

        string RenewPairingCode();

        Task<IReadOnlyList<CameraDevice>> GetCamerasAsync();

        Task<bool> SelectCameraAsync(string? id, bool highResolution);

        void GiveConsent();

        void WithdrawConsent();
    }
}

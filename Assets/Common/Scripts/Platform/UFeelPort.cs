using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using GameHub.Platform;
using UFeel;
using UnityEngine;

namespace GameHub.Common
{
    public sealed class UFeelPort : IUFeel
    {
        public bool IsAvailable => UFeelAPI.IsAvailable;

        public string? StartError => UFeelAPI.StartError;

        public string? DemoVideo => UFeelAPI.DemoVideo;

        public UFeelStatus FrameStatus => UFeelAPI.FrameStatus;

        public string? StatusMessage => UFeelAPI.StatusMessage;

        public UFeelSnapshot? Latest => UFeelAPI.Session?.Latest;

        public EmotionResult Emotions => UFeelAPI.Emotion.Current;

        public bool IsEmotionCalibrated => UFeelAPI.Emotion.IsCalibrated;

        public bool IsEmotionCalibrating => UFeelAPI.Emotion.IsCalibrating;

        public bool IsEmotionInUse => UFeelAPI.Emotion.IsInUse;

        public EyeTrackingResult EyeTracking => UFeelAPI.EyeTracking.Current;

        public bool IsEyeTrackingCalibrated => UFeelAPI.EyeTracking.IsCalibrated;

        public bool IsEyeTrackingCalibrating => UFeelAPI.EyeTracking.IsCalibrating;

        public bool IsEyeTrackingInUse => UFeelAPI.EyeTracking.IsInUse;

        public HandTrackingResult HandTracking => UFeelAPI.HandTracking.Current;

        public BodyTrackingResult BodyTracking => UFeelAPI.BodyTracking.Current;

        public bool IsPlayerRecognitionSupported => UFeelAPI.FaceRecognition.IsSupported;

        public bool IsPlayerRecognitionEnabled
        {
            get => UFeelAPI.FaceRecognition.IsEnabled;
            set => UFeelAPI.FaceRecognition.IsEnabled = value;
        }

        public bool CanChangePlayer
        {
            get => UFeelAPI.FaceRecognition.CanChangePerson;
            set => UFeelAPI.FaceRecognition.CanChangePerson = value;
        }

        public FaceRecognitionResult PlayerRecognition => UFeelAPI.FaceRecognition.Current;

        public uint PlayerId => UFeelAPI.FaceRecognition.PersonId;

        public IReadOnlyList<uint> Players => UFeelAPI.FaceRecognition.People;

        public bool IsRememberingPlayer => UFeelAPI.FaceRecognition.IsRemembering;

        public bool IsSpeechRunning => UFeelAPI.SpeechToText.IsRunning;

        public string? Speech => UFeelAPI.SpeechToText.Current;

        public string? SelectedMicrophoneId => UFeelAPI.SpeechToText.SelectedMicrophoneId;

        public SpeechLanguage SpeechLanguage => UFeelAPI.SpeechToText.Language;

        public uint HeartRate => UFeelAPI.HeartRate.Current;

        public float? HeartRateVariability => UFeelAPI.HeartRate.Variability;

        public float? HeartRateStress => UFeelAPI.HeartRate.Stress;

        public string PairingCode => UFeelAPI.HeartRate.PairingCode;

        public string? SelectedCameraId => UFeelAPI.Cameras.SelectedId;

        public bool IsHighResolution => UFeelAPI.Cameras.IsHighResolution;

        public float CameraBrightness => UFeelAPI.CameraFeed.Brightness;

        public (int Width, int Height)? CameraFrameSize => UFeelAPI.CameraFeed.FrameSize;

        public bool IsCapturingCamera
        {
            get => UFeelAPI.CameraFeed.IsCapturing;
            set => UFeelAPI.CameraFeed.IsCapturing = value;
        }

        public PerformanceMode Performance
        {
            get => UFeelAPI.Performance;
            set => UFeelAPI.Performance = value;
        }

        public bool HasConsent => UFeelAPI.Consent.IsGiven;

        public event Action<uint>? PlayerChanged
        {
            add => UFeelAPI.FaceRecognition.PersonChanged += value;
            remove => UFeelAPI.FaceRecognition.PersonChanged -= value;
        }

        public event Action? MicrophonesChanged
        {
            add => UFeelAPI.SpeechToText.MicrophonesChanged += value;
            remove => UFeelAPI.SpeechToText.MicrophonesChanged -= value;
        }

        public event Action? SpeechLanguageChanged
        {
            add => UFeelAPI.SpeechToText.LanguageChanged += value;
            remove => UFeelAPI.SpeechToText.LanguageChanged -= value;
        }

        public FeatureTiming Timing(DetectionType feature) => UFeelAPI.Timing(feature);

        public void CorrectEyeTrackingDrift(float x, float y) => UFeelAPI.EyeTracking.CorrectDrift(new Vector2(x, y));

        public Task<EyeTrackingCalibrationResult> CalibrateEyeTrackingAsync(IEyeTrackingCalibrationPresenter presenter) => UFeelAPI.EyeTracking.CalibrateAsync(presenter);

        public void CancelEyeTrackingCalibration() => UFeelAPI.EyeTracking.CancelCalibration();

        public Task<EmotionCalibrationResult> CalibrateEmotionsAsync(IEmotionCalibrationPresenter presenter) => UFeelAPI.Emotion.CalibrateAsync(presenter);

        public void CancelEmotionCalibration() => UFeelAPI.Emotion.CancelCalibration();

        public Task<bool> ResetEmotionCalibrationAsync() => UFeelAPI.Emotion.ResetCalibrationAsync();

        public Task<uint> RememberPlayerAsync() => UFeelAPI.FaceRecognition.RememberAsync();

        public void CancelRememberingPlayer() => UFeelAPI.FaceRecognition.CancelRemembering();

        public string? PlayerName(uint player) => UFeelAPI.FaceRecognition.NameOf(player);

        public bool RenamePlayer(uint player, string name) => UFeelAPI.FaceRecognition.Rename(player, name);

        public Task<bool> ForgetPlayerAsync(uint player) => UFeelAPI.FaceRecognition.ForgetAsync(player);

        public Task<bool> ForgetEveryPlayerAsync() => UFeelAPI.FaceRecognition.ForgetEveryoneAsync();

        public void StartSpeech() => UFeelAPI.SpeechToText.StartDetection();

        public void StopSpeech() => UFeelAPI.SpeechToText.StopDetection();

        public Task<IReadOnlyList<MicrophoneDevice>> GetMicrophonesAsync() => UFeelAPI.SpeechToText.GetMicrophonesAsync();

        public Task<bool> SelectMicrophoneAsync(string? id) => UFeelAPI.SpeechToText.SelectMicrophoneAsync(id);

        public Task<bool> SetSpeechLanguageAsync(SpeechLanguage language) => UFeelAPI.SpeechToText.SetLanguageAsync(language);

        public bool TryDequeueSpeechUtterance([NotNullWhen(true)] out SpeechUtterance? utterance) =>
            UFeelAPI.SpeechToText.TryDequeueUtterance(out utterance);

        public void ClearSpeechUtterances() => UFeelAPI.SpeechToText.ClearUtterances();

        public void SetSpeechEndpointer(SpeechEndpointer endpointer) => UFeelAPI.SpeechToText.SetEndpointer(endpointer);

        public void SetSpeechVocabulary(IReadOnlyList<string> phrases) => UFeelAPI.SpeechToText.SetVocabulary(phrases);

        public void ClearSpeechVocabulary() => UFeelAPI.SpeechToText.ClearVocabulary();

        public Task<bool> IsSpeechWordKnownAsync(string word) => UFeelAPI.SpeechToText.IsWordKnownAsync(word);

        public string RenewPairingCode() => UFeelAPI.HeartRate.RenewPairingCode();

        public Task<IReadOnlyList<CameraDevice>> GetCamerasAsync() => UFeelAPI.Cameras.GetAsync();

        public Task<bool> SelectCameraAsync(string? id, bool highResolution) => UFeelAPI.Cameras.SelectAsync(id, highResolution);

        public void GiveConsent() => UFeelAPI.Consent.Give();

        public void WithdrawConsent() => UFeelAPI.Consent.Withdraw();
    }
}

using BookReader.Logging;
using BookReader.Services;
using Microsoft.Maui.ApplicationModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookReader.TTS
{
#if ANDROID
    using Android.Content;
    using Android.Speech.Tts;
    using Java.Util;
#elif WINDOWS
    using Windows.Media.Core;
    using Windows.Media.Playback;
    using Windows.Media.SpeechSynthesis;
#endif

    public class AndroidTtsService
#if ANDROID
        : Java.Lang.Object, TextToSpeech.IOnInitListener, IDisposable
#else
        : IDisposable
#endif
    {
        private const string UtterancePrefix = "BookReader";

        private readonly Logger _logger;
        private readonly SettingsService _settings;
        private readonly List<string> _paragraphs = new();

        private int _currentIndex;
        private int _generation;
        private bool _isReading;
        private bool _isPaused;

        public event Action<int>? ParagraphStarted;
        public event Action<int>? ParagraphCompleted;
        public event Action? PlaybackStateChanged;

        public bool IsSpeaking => _isReading && !_isPaused;
        public bool IsPaused => _isPaused;
        public float SpeechRate => _settings.SpeechRate;

        public void SetSpeechRate(float value)
        {
            var speechRate = Math.Clamp(
                value,
                SettingsService.MinSpeechRate,
                SettingsService.MaxSpeechRate);

            _settings.SpeechRate = speechRate;

#if ANDROID
            if (_isReady)
                _tts?.SetSpeechRate(speechRate);
#elif WINDOWS
            _synthesizer.Options.SpeakingRate = speechRate;
#endif

            _logger.Info("TTS", $"Speech rate changed to {speechRate:0.0}x");
        }

#if ANDROID
        private TextToSpeech? _tts;
        private bool _isReady;

        public AndroidTtsService(Logger logger, SettingsService settings)
        {
            _logger = logger;
            _settings = settings;

            var context = Android.App.Application.Context;
            _tts = new TextToSpeech(context, this);
            _tts.SetOnUtteranceProgressListener(new TtsProgressListener(this));
        }

        public void OnInit(OperationResult status)
        {
            if (status != OperationResult.Success || _tts == null)
            {
                _logger.Error("TTS", "Android speech engine initialization failed.");
                return;
            }

            var result = _tts.SetLanguage(new Locale("ru"));

            if (result == LanguageAvailableResult.MissingData ||
                result == LanguageAvailableResult.NotSupported)
            {
                _logger.Error("TTS", "Russian voice is not installed or supported.");
                return;
            }

            _isReady = true;
            _tts.SetSpeechRate(_settings.SpeechRate);
            _logger.Info("TTS", $"Android engine ready. SpeechRate={_settings.SpeechRate}");

            if (_isReading && !_isPaused)
                SpeakAndroidCurrent();
        }

        public void OnSpeechStarted(string? utteranceId)
        {
            if (!TryParseUtteranceId(utteranceId, out var generation, out var index))
                return;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (generation != _generation ||
                    !_isReading ||
                    _isPaused ||
                    index != _currentIndex)
                {
                    return;
                }

                ParagraphStarted?.Invoke(index);
                NotifyStateChanged();
            });
        }

        public void OnSpeechCompleted(string? utteranceId)
        {
            if (!TryParseUtteranceId(utteranceId, out var generation, out var index))
                return;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (generation != _generation ||
                    !_isReading ||
                    _isPaused ||
                    index != _currentIndex)
                {
                    return;
                }

                ParagraphCompleted?.Invoke(index);
                _currentIndex++;

                if (_currentIndex < _paragraphs.Count)
                    SpeakAndroidCurrent();
                else
                    FinishPlayback();
            });
        }

        private void SpeakAndroidCurrent()
        {
            if (!_isReady || _tts == null || !_isReading || _isPaused)
                return;

            if (_currentIndex >= _paragraphs.Count)
            {
                FinishPlayback();
                return;
            }

            var utteranceId = $"{UtterancePrefix}:{_generation}:{_currentIndex}";
            var result = _tts.Speak(
                _paragraphs[_currentIndex],
                QueueMode.Flush,
                null,
                utteranceId);

            if (result != OperationResult.Success)
            {
                _logger.Error("TTS", $"Could not start paragraph {_currentIndex}.");
                FinishPlayback();
            }
        }
#elif WINDOWS
        private readonly SpeechSynthesizer _synthesizer;
        private readonly MediaPlayer _mediaPlayer;
        private SpeechSynthesisStream? _currentStream;
        private int _playingIndex = -1;

        public AndroidTtsService(Logger logger, SettingsService settings)
        {
            _logger = logger;
            _settings = settings;

            _synthesizer = new SpeechSynthesizer();
            _synthesizer.Options.SpeakingRate = _settings.SpeechRate;

            var russianVoice = SpeechSynthesizer.AllVoices.FirstOrDefault(
                voice => voice.Language.StartsWith(
                    "ru",
                    StringComparison.OrdinalIgnoreCase));

            if (russianVoice != null)
                _synthesizer.Voice = russianVoice;

            _mediaPlayer = new MediaPlayer();
            _mediaPlayer.MediaEnded += OnMediaEnded;
        }

        private async Task SpeakWindowsCurrentAsync(int generation)
        {
            if (generation != _generation ||
                !_isReading ||
                _isPaused)
            {
                return;
            }

            if (_currentIndex >= _paragraphs.Count)
            {
                FinishPlayback();
                return;
            }

            var index = _currentIndex;

            try
            {
                // Apply the persisted setting before synthesizing each paragraph.
                _synthesizer.Options.SpeakingRate = _settings.SpeechRate;

                var stream = await _synthesizer.SynthesizeTextToStreamAsync(
                    _paragraphs[index]);

                if (generation != _generation ||
                    !_isReading ||
                    _isPaused ||
                    index != _currentIndex)
                {
                    stream.Dispose();
                    return;
                }

                ReleaseCurrentStream();

                _currentStream = stream;
                _playingIndex = index;

                _mediaPlayer.Source = MediaSource.CreateFromStream(
                    stream,
                    stream.ContentType);

                _mediaPlayer.Play();

                ParagraphStarted?.Invoke(index);
                NotifyStateChanged();
            }
            catch (Exception ex)
            {
                _logger.Error("TTS", $"Windows speech synthesis failed: {ex}");
                FinishPlayback();
            }
        }

        private void OnMediaEnded(MediaPlayer sender, object args)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (!_isReading || _isPaused || _playingIndex < 0)
                    return;

                var completedIndex = _playingIndex;

                ReleaseCurrentStream();

                ParagraphCompleted?.Invoke(completedIndex);
                _currentIndex = completedIndex + 1;

                if (_currentIndex < _paragraphs.Count)
                    _ = SpeakWindowsCurrentAsync(_generation);
                else
                    FinishPlayback();
            });
        }

        private void ReleaseCurrentStream()
        {
            _mediaPlayer.Source = null;
            _currentStream?.Dispose();
            _currentStream = null;
            _playingIndex = -1;
        }
#else
        public AndroidTtsService(Logger logger, SettingsService settings)
        {
            _logger = logger;
            _settings = settings;
        }
#endif

        public void Start(string text) => Start(new[] { text }, 0);

        public void Start(IEnumerable<string> paragraphs) => Start(paragraphs, 0);

        public void Start(IEnumerable<string> paragraphs, int startIndex)
        {
            Stop();

            _paragraphs.AddRange(
                paragraphs.Where(text => !string.IsNullOrWhiteSpace(text)));

            if (_paragraphs.Count == 0)
            {
                NotifyStateChanged();
                return;
            }

            _currentIndex = Math.Clamp(startIndex, 0, _paragraphs.Count - 1);
            _isReading = true;
            _isPaused = false;

            NotifyStateChanged();

#if ANDROID
            if (_isReady)
                SpeakAndroidCurrent();
#elif WINDOWS
            _ = SpeakWindowsCurrentAsync(_generation);
#else
            _logger.Warn("TTS", "Speech playback is not implemented for this platform.");
            FinishPlayback();
#endif
        }

        public void Pause()
        {
            if (!_isReading)
                return;

            _generation++;
            _isReading = false;
            _isPaused = true;

#if ANDROID
            _tts?.Stop();
#elif WINDOWS
            _mediaPlayer.Pause();
#endif

            NotifyStateChanged();
        }

        public void Resume()
        {
            if (!_isPaused || _paragraphs.Count == 0)
                return;

            _isPaused = false;
            _isReading = true;

            NotifyStateChanged();

#if ANDROID
            SpeakAndroidCurrent();
#elif WINDOWS
            if (_currentStream != null && _playingIndex == _currentIndex)
                _mediaPlayer.Play();
            else
                _ = SpeakWindowsCurrentAsync(_generation);
#else
            FinishPlayback();
#endif
        }

        public void Stop()
        {
            _generation++;
            _isReading = false;
            _isPaused = false;
            _currentIndex = 0;
            _paragraphs.Clear();

#if ANDROID
            _tts?.Stop();
#elif WINDOWS
            _mediaPlayer.Pause();
            ReleaseCurrentStream();
#endif

            NotifyStateChanged();
        }

        private void FinishPlayback()
        {
            _isReading = false;
            _isPaused = false;
            NotifyStateChanged();
        }

        private void NotifyStateChanged()
        {
            PlaybackStateChanged?.Invoke();
        }

#if ANDROID
        private static bool TryParseUtteranceId(
            string? utteranceId,
            out int generation,
            out int index)
        {
            generation = 0;
            index = 0;

            if (string.IsNullOrWhiteSpace(utteranceId))
                return false;

            var parts = utteranceId.Split(':');

            return parts.Length == 3 &&
                   parts[0] == UtterancePrefix &&
                   int.TryParse(parts[1], out generation) &&
                   int.TryParse(parts[2], out index);
        }

        public new void Dispose()
        {
            Stop();

            if (_tts != null)
            {
                _tts.Shutdown();
                _tts.Dispose();
                _tts = null;
            }

            _isReady = false;
            base.Dispose();
        }
#elif WINDOWS
        public void Dispose()
        {
            Stop();
            _mediaPlayer.MediaEnded -= OnMediaEnded;
            _mediaPlayer.Dispose();
            _synthesizer.Dispose();
        }
#else
        public void Dispose() => Stop();
#endif
    }
}

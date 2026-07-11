using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookReader.TTS
{
#if ANDROID
    using Android.Content;
    using Android.Speech.Tts;
    using Java.Util;
#endif
    using BookReader.Models;
    using BookReader.Logging;
    using BookReader.Services;

    public class AndroidTtsService
#if ANDROID
        : Java.Lang.Object, TextToSpeech.IOnInitListener, IDisposable
#endif
    {
#if ANDROID
        private readonly SettingsService _settings;
        private TextToSpeech _tts;
        private readonly Queue<string> _queue = new();
        private bool _isReading;
        private const string UtteranceId = "BookReader";
        private bool _isReady;
        //private string _lastSpokenText = string.Empty;
        private readonly Logger _logger;
        public AndroidTtsService(Logger logger, SettingsService settings)
        {
            _logger = logger;
            _settings = settings;
            var context = Android.App.Application.Context;
            _tts = new TextToSpeech(context, this);
            _tts.SetOnUtteranceProgressListener(
    new TtsProgressListener(this));
          
        }
        public void OnSpeechCompleted()
        {
#if ANDROID
            MainThread.BeginInvokeOnMainThread(SpeakNext);
#endif
        }
        public void OnInit(OperationResult status)
        {
            if (status == OperationResult.Success)
            {
                var locale = new Locale("ru");
                var result = _tts.SetLanguage(locale);

                if (result != LanguageAvailableResult.MissingData && result != LanguageAvailableResult.NotSupported)
                {
                    _isReady = true;
                    _tts.SetSpeechRate(_settings.SpeechRate);

                    _logger.Info(
                        "TTS",
                        $"Initialized. SpeechRate={_settings.SpeechRate}");
                }
            }
        }
#endif

        public void Start(string text)
        {
#if ANDROID
            if (!_isReady || _tts == null)
                return;

            _queue.Enqueue(text);

            if (!_isReading)
                SpeakNext();
#endif
        }
        private void SpeakNext()
        {
#if ANDROID          
            if (_queue.Count == 0)
            {
                _isReading = false;
                return;
            }

            _isReading = true;

            var text = _queue.Dequeue();

            _tts.Speak(
                text,
                QueueMode.Flush,
                null,
                UtteranceId);
      #endif  
        }



        public void Stop()
        {
#if ANDROID
            _queue.Clear();

            _isReading = false;

            _tts?.Stop();

            _logger.Info("TTS", "Stopped");
#endif
        }
        public void Start(IEnumerable<string> paragraphs)
        {
            foreach (var paragraph in paragraphs)
            {
                Start(paragraph);
            }
        }

        public bool IsSpeaking
        {
            get
            {
#if ANDROID
                return _tts != null && _tts.IsSpeaking;
#else
        return false;
#endif
            }
        }

#if ANDROID
        public new void Dispose()
        {
            if (_tts != null)
            {
                _tts.Stop();
                _tts.Shutdown();
                _tts.Dispose();
                _tts = null;
            }
            _isReady = false;
            base.Dispose();
        }
#endif
    }

}

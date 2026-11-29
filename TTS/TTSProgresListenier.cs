namespace BookReader.TTS;

#if ANDROID
using Android.Speech.Tts;

public sealed class TtsProgressListener : UtteranceProgressListener
{
    private readonly AndroidTtsService _ttsService;

    public TtsProgressListener(AndroidTtsService ttsService)
    {
        _ttsService = ttsService;
    }

    public override void OnStart(string? utteranceId)
    {
        _ttsService.OnSpeechStarted(utteranceId);
    }

    public override void OnDone(string? utteranceId)
    {
        _ttsService.OnSpeechCompleted(utteranceId);
    }

    public override void OnError(string? utteranceId)
    {
        _ttsService.OnSpeechCompleted(utteranceId);
    }
}
#endif

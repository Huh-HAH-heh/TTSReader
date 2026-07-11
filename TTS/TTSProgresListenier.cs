
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookReader.TTS
{
    
#if ANDROID
using Android.Speech.Tts;
#endif

#if ANDROID
public class TtsProgressListener : UtteranceProgressListener
{
    private readonly AndroidTtsService _ttsService;

    public TtsProgressListener(AndroidTtsService ttsService)
    {
        _ttsService = ttsService;
    }

    public override void OnStart(string? utteranceId)
    {
    }

    public override void OnDone(string? utteranceId)
    {
        _ttsService.OnSpeechCompleted();
    }

    public override void OnError(string? utteranceId)
    {
        _ttsService.OnSpeechCompleted();
    }
}
#endif
}
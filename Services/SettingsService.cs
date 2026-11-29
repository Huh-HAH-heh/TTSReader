using BookReader.Logging;
using Microsoft.Maui.Storage;

namespace BookReader.Services;

public class SettingsService
{
    public const float MinSpeechRate = 0.5f;
    public const float MaxSpeechRate = 2.0f;

    private readonly Logger _logger;

    public SettingsService(Logger logger)
    {
        _logger = logger;
    }

    public string? LibraryUri
    {
        get
        {
            try
            {
                var folder = Preferences.Get("LibraryUri", null);

                if (string.IsNullOrWhiteSpace(folder))
                    _logger.Info("SETTINGS", "Library folder is not configured");

                return folder;
            }
            catch (Exception ex)
            {
                _logger.Error("SETTINGS", $"Failed to read LibraryUri: {ex.Message}");
                return null;
            }
        }
        set
        {
            try
            {
                Preferences.Set("LibraryUri", value);
                _logger.Info("SETTINGS", $"Library folder saved: {value}");
            }
            catch (Exception ex)
            {
                _logger.Error("SETTINGS", $"Failed to save LibraryUri: {ex.Message}");
            }
        }
    }

    public bool HasLibraryFolder => !string.IsNullOrEmpty(LibraryUri);

    public float SpeechRate
    {
        get
        {
            try
            {
                var savedRate = Preferences.Get("SpeechRate", 1.0f);
                return Math.Clamp(savedRate, MinSpeechRate, MaxSpeechRate);
            }
            catch (Exception ex)
            {
                _logger.Error("SETTINGS", $"Failed to read SpeechRate: {ex.Message}");
                return 1.0f;
            }
        }
        set
        {
            var speechRate = Math.Clamp(value, MinSpeechRate, MaxSpeechRate);

            try
            {
                Preferences.Set("SpeechRate", speechRate);
                _logger.Info("SETTINGS", $"SpeechRate = {speechRate:0.0}x");
            }
            catch (Exception ex)
            {
                _logger.Error("SETTINGS", $"Failed to save SpeechRate: {ex.Message}");
            }
        }
    }
}

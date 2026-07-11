using System;
using Microsoft.Maui.Storage;
using BookReader.Logging;

namespace BookReader.Services;

public class SettingsService
{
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
                var folder = Preferences.Get(
                    "LibraryUri",
                    null);


                if (string.IsNullOrWhiteSpace(folder))
                {
                    _logger.Info(
                        "SETTINGS",
                        "Library folder is not configured");
                }

                return folder;
            }
            catch (Exception ex)
            {
                _logger.Error(
                    "SETTINGS",
                    $"Failed to read LibraryUri: {ex.Message}");

                return null;
            }
        }

        set
        {
            try
            {
                Preferences.Set(
                    "LibraryUri",
                    value);


                _logger.Info(
                    "SETTINGS",
                    $"Library folder saved: {value}");
            }
            catch (Exception ex)
            {
                _logger.Error(
                    "SETTINGS",
                    $"Failed to save LibraryUri: {ex.Message}");
            }
        }
    }


    public bool HasLibraryFolder
    {
        get
        {
            var result =
                !string.IsNullOrEmpty(LibraryUri);


            _logger.Info(
                "SETTINGS",
                $"Library folder exists: {result}");


            return result;
        }
    }
    public float SpeechRate
    {
        get => Preferences.Get("SpeechRate", 1.0f);

        set
        {
            Preferences.Set("SpeechRate", value);

            _logger.Info(
                "SETTINGS",
                $"SpeechRate = {value}");
        }
    }

}
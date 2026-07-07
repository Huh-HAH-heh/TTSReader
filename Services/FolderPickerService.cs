using System.Threading.Tasks;
using BookReader.Logging;

namespace BookReader.Services;

public class FolderPickerService
{
    private readonly Logger _logger;

#if ANDROID
    private readonly AndroidFolderPickerService _androidPicker;
#endif


    public FolderPickerService(
        Logger logger
#if ANDROID
        ,
        AndroidFolderPickerService androidPicker
#endif
        )
    {
        _logger = logger;

#if ANDROID
        _androidPicker = androidPicker;
#endif
    }


    public async Task<string?> PickFolderAsync()
    {
        _logger.Info(
            "FOLDER",
            "Folder picker opened");


#if ANDROID

        var uri =
            await _androidPicker.PickFolderAsync();


        if (uri == null)
        {
            _logger.Info(
                "FOLDER",
                "Folder selection cancelled");

            return null;
        }


        var uriString =
            uri.ToString();


        _logger.Info(
            "FOLDER",
            $"Folder selected URI: {uriString}");


        return uriString;

#else

        _logger.Info(
            "FOLDER",
            "Folder picker not supported");

        return null;

#endif
    }
}
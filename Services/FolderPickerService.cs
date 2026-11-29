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
        _logger.Info("FOLDER", "Folder picker opened");

#if ANDROID
        var uri = await _androidPicker.PickFolderAsync();

        if (uri == null)
        {
            _logger.Info("FOLDER", "Folder selection cancelled");
            return null;
        }

        var uriString = uri.ToString();

        _logger.Info("FOLDER", $"Folder selected URI: {uriString}");

        return uriString;
#elif WINDOWS
        try
        {
            var picker = new global::Windows.Storage.Pickers.FolderPicker
            {
                SuggestedStartLocation =
                    global::Windows.Storage.Pickers.PickerLocationId.DocumentsLibrary
            };

            picker.FileTypeFilter.Add("*");

            var mauiWindow = Microsoft.Maui.Controls.Application.Current?.Windows.FirstOrDefault();

            if (mauiWindow?.Handler?.PlatformView is not { } platformWindow)
                throw new InvalidOperationException("The application window is not ready.");

            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(platformWindow);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

            var folder = await picker.PickSingleFolderAsync();

            if (folder == null)
            {
                _logger.Info("FOLDER", "Folder selection cancelled");
                return null;
            }

            _logger.Info("FOLDER", $"Folder selected: {folder.Path}");

            return folder.Path;
        }
        catch (Exception ex)
        {
            _logger.Error("FOLDER", $"Folder picker failed: {ex}");
            throw;
        }
#else
        _logger.Warn("FOLDER", "Folder picker is not implemented for this platform.");
        return null;
#endif
    }
}

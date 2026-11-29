using BookReader.Logging;

namespace BookReader.Services;

public class LibraryImportService
{
    private readonly SettingsService _settings;
    private readonly ImportService _importer;
    private readonly Logger _logger;
    private readonly BookStorageService _bookStorageService;

    public LibraryImportService(
        SettingsService settings,
        ImportService importer,
        Logger logger,
        BookStorageService bookStorageService)
    {
        _settings = settings;
        _importer = importer;
        _logger = logger;
        _bookStorageService = bookStorageService;
    }

    public async Task ImportAsync()
    {
        var libraryUri = _settings.LibraryUri;

        if (string.IsNullOrWhiteSpace(libraryUri))
            throw new InvalidOperationException("Сначала выберите папку с FB2-книгами.");

        _logger.Info("IMPORT", $"Library import started: {libraryUri}");

        try
        {
#if ANDROID
            await _bookStorageService.CopyFromUriAsync(libraryUri);
#else
            await _bookStorageService.CopyFromFolderAsync(libraryUri);
#endif

            await _importer.ScanAsync();

            _logger.Info("IMPORT", "Library import finished");
        }
        catch (Exception ex)
        {
            _logger.Error("IMPORT", $"Library import failed: {ex}");
            throw;
        }
    }
}

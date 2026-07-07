////using Bookreader;
////using BookReader.Services;
////using BookReader.Logging;
////public class LibraryImportService
////{
////    private readonly SettingsService _settings;
////    private readonly BookFinderService _finder;
////    private readonly StorageService _storage;
////    private readonly ImportService _importer;
////    private readonly Logger _logger;
////    private readonly BookStorageService _bookStorageService;
////    public LibraryImportService(
////        SettingsService settings,
////        BookFinderService finder,
////        StorageService storage,
////        ImportService importer,
////        Logger logger, BookStorageService bookStorageService)
////    {
////        _settings = settings;
////        _finder = finder;
////        _storage = storage;
////        _importer = importer;
////        _logger = logger;
////        _bookStorageService = bookStorageService;
////    }

////    public async Task ImportAsync()
////    {
////        try
////        {
////            _storage.Initialize();
////            var files = _finder.FindFb2Files(_settings.LibraryFolder);
////            await _bookStorageService.CopyAsync(files);

////            // позже:
////            // await _bookStorage.CopyAsync(files);

////            await _importer.ScanAsync();

////            _logger.Info("IMPORT", "Library imported");
////        }
////        catch (Exception ex)
////        {
////            _logger.Error("IMPORT", ex.ToString());
////        }
////    }
////}
//using System;
//using System.Linq;
//using System.Threading.Tasks;
//using Bookreader;
//using BookReader.Logging;

//namespace BookReader.Services;

//public class LibraryImportService
//{
//    private readonly SettingsService _settings;
//    //private readonly BookFinderService _finder;
//    //private readonly StorageService _storage;
//    private readonly ImportService _importer;
//    private readonly Logger _logger;
//    private readonly BookStorageService _bookStorageService;


//    public LibraryImportService(
//        SettingsService settings,
//        //BookFinderService finder,
//        //StorageService storage,
//        ImportService importer,
//        Logger logger,
//        BookStorageService bookStorageService)
//    {
//        _settings = settings;
//        //_finder = finder;
//        //_storage = storage;
//        _importer = importer;
//        _logger = logger;
//        _bookStorageService = bookStorageService;
//    }


//    public async Task ImportAsync()
//    {
//        var startTime = DateTime.Now;


//        _logger.Info(
//            "IMPORT",
//            "Library import started");


//        try
//        {




//            if (string.IsNullOrWhiteSpace(_settings.LibraryUri))
//            {
//                _logger.Error(
//                    "IMPORT",
//                    "Library folder path is empty. Import aborted.");

//                return;
//            }


//            _logger.Info(
//                "IMPORT",
//                $"Source library folder: {_settings.LibraryUri}");

//            var folder = _settings.LibraryUri;

//            _logger.Info(
//                "IMPORT",
//                $"Folder: {folder}");

//            _logger.Info(
//                "IMPORT",
//                $"Exists: {Directory.Exists(folder)}");
//            _logger.Info(
//                "FINDER",
//                "Searching FB2 files...");

//            await _bookStorageService.CopyFromUriAsync(
//                _settings.LibraryUri);

//            _logger.Info(
//                "COPY",
//                "Copy stage completed");


//            _logger.Info(
//                "DATABASE",
//                "Starting database import scan...");


//            await _importer.ScanAsync();


//            var elapsed = DateTime.Now - startTime;


//            _logger.Info(
//                "IMPORT",
//                "Library import finished successfully");


//            _logger.Info(
//                "IMPORT",
//                $"Total import time: {elapsed.TotalMilliseconds} ms");
//        }
//        catch (UnauthorizedAccessException ex)
//        {
//            _logger.Error(
//                "IMPORT",
//                $"Access denied during import: {ex.Message}");
//        }
//        catch (Exception ex)
//        {
//            _logger.Error(
//                "IMPORT",
//                $"Import failed: {ex}");
//        }
//    }
//}
using System;
using System.Threading.Tasks;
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
        var startTime = DateTime.Now;


        _logger.Info(
            "IMPORT",
            "Library import started");


        try
        {
            var libraryUri = _settings.LibraryUri;


            if (string.IsNullOrWhiteSpace(libraryUri))
            {
                _logger.Error(
                    "IMPORT",
                    "Library folder is not configured");

                return;
            }



            _logger.Info(
                "IMPORT",
                $"Source library URI: {libraryUri}");



#if ANDROID

            _logger.Info(
                "COPY",
                "Starting Android SAF copy...");


            await _bookStorageService.CopyFromUriAsync(
                libraryUri);


#else

            _logger.Info(
                "COPY",
                "Starting file system copy...");

#endif



            _logger.Info(
                "COPY",
                "Copy stage completed");



            _logger.Info(
                "DATABASE",
                "Starting database import scan...");


            await _importer.ScanAsync();



            var elapsed =
                DateTime.Now - startTime;



            _logger.Info(
                "IMPORT",
                "Library import finished successfully");


            _logger.Info(
                "IMPORT",
                $"Total import time: {elapsed.TotalMilliseconds} ms");
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.Error(
                "IMPORT",
                $"Access denied: {ex.Message}");
        }
        catch (Exception ex)
        {
            _logger.Error(
                "IMPORT",
                $"Import failed: {ex}");
        }
    }
}
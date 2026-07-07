//using Bookreader;
//using BookReader.Logging;
//using BookReader.Services;

//namespace BookReader;

//public partial class App : Application
//{
//    private readonly SettingsService _settings;
//    private readonly FolderPickerService _folderPicker;


//    public App(
//        AppShell shell,
//        LibraryImportService libraryImportService,
//        Logger logger,
//        DatabaseService database,
//        SettingsService settings,
//        FolderPickerService folderPicker)
//    {
//        InitializeComponent();

//        _settings = settings;
//        _folderPicker = folderPicker;

//        MainPage = shell;

//        _ = InitializeAsync(
//            database,
//            libraryImportService,
//            logger);
//    }


//    private async Task InitializeAsync(
//        DatabaseService database,
//        LibraryImportService library,
//        Logger logger)
//    {
//        try
//        {
//            logger.Info("APP", "Initialization started");


//            await database.InitializeAsync();

//            logger.Info(
//                "DB",
//                "Database initialized");


//            if (!_settings.HasLibraryFolder)
//            {
//                logger.Info(
//                    "SETTINGS",
//                    "Library folder not selected");


//                var folder =
//                    await _folderPicker.PickFolderAsync();


//                if (folder == null)
//                {
//                    logger.Info(
//                        "SETTINGS",
//                        "User cancelled folder selection");

//                    return;
//                }


//                _settings.LibraryFolder = folder;


//                logger.Info(
//                    "SETTINGS",
//                    $"Library folder: {folder}");
//            }


//            await library.ImportAsync();


//            logger.Info(
//                "IMPORT",
//                "Library import finished");


//            logger.Info(
//                "APP",
//                "Initialization finished");
//        }
//        catch (Exception ex)
//        {
//            logger.Error(
//                "APP",
//                ex.ToString());
//        }
//    }
//}
using Bookreader;
using BookReader.Logging;
using BookReader.Models;
using BookReader.Services;
using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;

namespace BookReader;

public partial class App : Application
{
    private readonly SettingsService _settings;
    private readonly FolderPickerService _folderPicker;
    private readonly LibraryImportService _libraryImportService;
    private readonly DatabaseService _database;
    private readonly Logger _logger;

    public App(
        AppShell shell,
        LibraryImportService libraryImportService,
        Logger logger,
        DatabaseService database,
        SettingsService settings,
        FolderPickerService folderPicker)
    {
        InitializeComponent();

        _settings = settings;
        _folderPicker = folderPicker;
        _libraryImportService = libraryImportService;
        _database = database;
        _logger = logger;

        MainPage = shell;
    }


    protected override async void OnStart()
    {
        base.OnStart();

        // Запускаем асинхронную инициализацию без блокировки конструктора
        await InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        try
        {
           
            _logger.Info("APP", "Initialization started");

            // Инициализируем базу данных
            await _database.InitializeAsync();
            _logger.Info("DB", "Database initialized");

            // Проверяем, выбрана ли папка библиотеки
            Preferences.Remove("LibraryUri");
            if (!_settings.HasLibraryFolder)
            {
                _logger.Info("SETTINGS", "Library folder not selected");

                // Запрашиваем папку у пользователя (теперь это безопасно)
                //var folder = await _folderPicker.PickFolderAsync();

                //if (folder == null)
                //{
                //    _logger.Info("SETTINGS", "User cancelled folder selection");
                //    return;
                //}

                //_settings.LibraryUri = folder;
                //_logger.Info("SETTINGS", $"Library folder saved: {folder}");
                var folder = await _folderPicker.PickFolderAsync();

                if (folder == null)
                {
                    _logger.Info(
                        "FOLDER",
                        "Folder selection cancelled");

                    return;
                }


                _settings.LibraryUri = folder.ToString();

                _logger.Info(
                    "FOLDER",
                    $"Folder saved: {folder}");
            }

            // Запускаем импорт книг
            _logger.Info("IMPORT", "Starting library import...");
            await _libraryImportService.ImportAsync();
            _logger.Info("IMPORT", "Library import finished");

            _logger.Info("APP", "Initialization finished successfully");
        }
        catch (Exception ex)
        {
            _logger.Error("APP_INIT_ERROR", ex.ToString());
        }
    }
}

namespace Bookreader;

using System;
using System.IO;
using BookReader.Logging;
using Microsoft.Maui.Storage;


public class StorageService
{
    private readonly Logger _logger;


    public string AppFolder { get; }

    public string BooksFolder { get; }

    public string DatabaseFolder { get; }

    public string LogsFolder { get; }

    public string CacheFolder { get; }


    public StorageService(Logger logger)
    {
        _logger = logger;


        try
        {
            AppFolder = FileSystem.AppDataDirectory;

            BooksFolder = Path.Combine(
                AppFolder,
                "Books");

            DatabaseFolder = Path.Combine(
                AppFolder,
                "Database");

            LogsFolder = Path.Combine(
                AppFolder,
                "Logs");

            CacheFolder = Path.Combine(
                AppFolder,
                "Cache");


            _logger.Info(
                "STORAGE",
                "Storage paths created");


            _logger.Info(
                "STORAGE",
                $"App folder: {AppFolder}");

            _logger.Info(
                "STORAGE",
                $"Books folder: {BooksFolder}");

            _logger.Info(
                "STORAGE",
                $"Database folder: {DatabaseFolder}");

            _logger.Info(
                "STORAGE",
                $"Logs folder: {LogsFolder}");

            _logger.Info(
                "STORAGE",
                $"Cache folder: {CacheFolder}");
        }
        catch (Exception ex)
        {
            _logger.Error(
                "STORAGE",
                $"Failed to create storage paths: {ex.Message}");

            throw;
        }
    }


    public void Initialize()
    {
        _logger.Info(
            "STORAGE",
            "Storage initialization started");


        try
        {
            Directory.CreateDirectory(AppFolder);

            Directory.CreateDirectory(BooksFolder);

            Directory.CreateDirectory(DatabaseFolder);

            Directory.CreateDirectory(LogsFolder);

            Directory.CreateDirectory(CacheFolder);


            _logger.Info(
                "STORAGE",
                "All storage folders initialized");


            LogFolderStatus();
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.Error(
                "STORAGE",
                $"Access denied while creating folders: {ex.Message}");

            throw;
        }
        catch (Exception ex)
        {
            _logger.Error(
                "STORAGE",
                $"Storage initialization failed: {ex.Message}");

            throw;
        }
    }


    private void LogFolderStatus()
    {
        _logger.Info(
            "STORAGE",
            $"AppFolder exists: {Directory.Exists(AppFolder)}");


        _logger.Info(
            "STORAGE",
            $"BooksFolder exists: {Directory.Exists(BooksFolder)}");


        _logger.Info(
            "STORAGE",
            $"DatabaseFolder exists: {Directory.Exists(DatabaseFolder)}");


        _logger.Info(
            "STORAGE",
            $"LogsFolder exists: {Directory.Exists(LogsFolder)}");


        _logger.Info(
            "STORAGE",
            $"CacheFolder exists: {Directory.Exists(CacheFolder)}");
    }
}
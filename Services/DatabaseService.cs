namespace Bookreader;

using SQLite;
using BookReader.Models;
using BookReader.Logging;
using System;
using System.IO;
using System.Threading.Tasks;

public class DatabaseService
{
    private readonly StorageService _storage;
    private readonly Logger _logger;

    private readonly SQLiteAsyncConnection _databaseConnection;
    private bool _isInitialized = false;
    public SQLiteAsyncConnection Database
    {
        get
        {
            if (!_isInitialized)
            {
                // Если таблицы еще нет, принудительно инициализируем прямо сейчас
                InitializeAsync().GetAwaiter().GetResult();
            }
            // Возвращаем физическое подключение без бесконечного зацикливания
            return _databaseConnection;
        }
    }


    public DatabaseService(
    StorageService storage,
    Logger logger)
    {
        _storage = storage;
        _logger = logger;

        try
        {
            // Гарантируем наличие папок
            _storage.Initialize();

            var dbPath = Path.Combine(
                _storage.DatabaseFolder,
                "BookReader.db3");
            //File.Delete(dbPath);

            _logger.Info(
                "DATABASE",
                $"Database path: {dbPath}");


            _databaseConnection = new SQLiteAsyncConnection(dbPath);



            _logger.Info(
                "DATABASE",
                "SQLite connection created");
        }
        catch (Exception ex)
        {
            _logger.Error(
                "DATABASE",
                $"Failed to create database connection: {ex.Message}");

            throw;
        }
    }

    public async Task InitializeAsync()
    {
        var startTime = DateTime.Now;
       
        if (_isInitialized) return;

        _logger.Info(
            "DATABASE",
            "Database initialization started");


        try
        {
            await _databaseConnection.CreateTableAsync<Book>();

            _isInitialized = true;


            _logger.Info(
                "DATABASE",
                "Book table created or already exists");


            var elapsed = DateTime.Now - startTime;


            _logger.Info(
                "DATABASE",
                $"Database initialized successfully. Time: {elapsed.TotalMilliseconds} ms");
        }
        catch (SQLiteException ex)
        {
            _logger.Error(
                "DATABASE",
                $"SQLite error during initialization: {ex.Message}");

            throw;
        }
        catch (Exception ex)
        {
            _logger.Error(
                "DATABASE",
                $"Database initialization failed: {ex.Message}");

            throw;
        }
    }
}
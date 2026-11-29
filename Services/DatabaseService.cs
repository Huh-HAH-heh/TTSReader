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
    private readonly Lazy<Task> _initialization;

    // This property only exposes the connection. It must never block on async work.
    public SQLiteAsyncConnection Database => _databaseConnection;

    public DatabaseService(
        StorageService storage,
        Logger logger)
    {
        _storage = storage;
        _logger = logger;

        try
        {
            _storage.Initialize();

            var dbPath = Path.Combine(
                _storage.DatabaseFolder,
                "BookReader.db3");

            _logger.Info("DATABASE", $"Database path: {dbPath}");

            _databaseConnection = new SQLiteAsyncConnection(dbPath);

            _logger.Info("DATABASE", "SQLite connection created");
        }
        catch (Exception ex)
        {
            _logger.Error(
                "DATABASE",
                $"Failed to create database connection: {ex}");

            throw;
        }

        // ExecutionAndPublication guarantees one shared initialization task,
        // even when several repository calls arrive at the same time.
        _initialization = new Lazy<Task>(
            InitializeCoreAsync,
            LazyThreadSafetyMode.ExecutionAndPublication);
    }

    public Task InitializeAsync() => _initialization.Value;

    private async Task InitializeCoreAsync()
    {
        var startTime = DateTime.UtcNow;

        _logger.Info("DATABASE", "Database initialization started");

        try
        {
            await _databaseConnection
                .CreateTableAsync<Book>()
                .ConfigureAwait(false);

            var elapsed = DateTime.UtcNow - startTime;

            _logger.Info("DATABASE", "Book table created or already exists");
            _logger.Info(
                "DATABASE",
                $"Database initialized successfully. Time: {elapsed.TotalMilliseconds:F1} ms");
        }
        catch (SQLiteException ex)
        {
            _logger.Error(
                "DATABASE",
                $"SQLite error during initialization: {ex}");

            throw;
        }
        catch (Exception ex)
        {
            _logger.Error(
                "DATABASE",
                $"Database initialization failed: {ex}");

            throw;
        }
    }
}

using Bookreader;
using BookReader.Logging;
using BookReader.Repositories;
using BookReader.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BookReader.Services
{
    public class SeedService
    {
        private readonly StorageService _storage;
        private readonly BookRepository _repository;
        private readonly Logger _logger;
        public SeedService(
            StorageService storage,
            BookRepository repository,
            Logger logger)
        {
            _storage = storage;
            //_repository = repository;
            _logger = logger;
        }
        public async Task CopyTestBooksAsync()
        {
            try
            {
                _logger.Info("SEED", "Copy started");

                var destination = Path.Combine(_storage.BooksFolder, "test.fb2");

                if (File.Exists(destination))
                {
                    _logger.Info("SEED", "Already exists");
                    return;
                }

                await using var source =
                    await FileSystem.OpenAppPackageFileAsync("01_kosta_i.fb2");

                await using var destinationStream = File.Create(destination);

                await source.CopyToAsync(destinationStream);

                _logger.Info("SEED", "Test book copied");
            }
            catch (Exception ex)
            {
                _logger.Error("SEED", ex.ToString());
            }
          
            
        }
    }
}

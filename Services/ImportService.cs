using Bookreader;
using BookReader.Logging;
using BookReader.Models;
using BookReader.Repositories;
using System;
using System.IO;
using System.Threading.Tasks;

namespace BookReader.Services
{
    public class ImportService
    {
        private readonly Fb2Parser _parser;
        private readonly StorageService _storage;
        private readonly BookRepository _repository;
        private readonly Logger _logger;
        private readonly Fb2CoverExtractor _coverExtractor;


        public ImportService(
            StorageService storage,
            BookRepository repository,
            Logger logger,
            Fb2Parser parser,
            Fb2CoverExtractor coverExtractor)
        {
            _storage = storage;
            _repository = repository;
            _logger = logger;
            _parser = parser;
            _coverExtractor = coverExtractor;
        }


        public async Task ScanAsync()
        {
            var startTime = DateTime.Now;

            int total = 0;
            int added = 0;
            int skipped = 0;
            int failed = 0;


            _logger.Info(
                "IMPORT",
                $"Scanning started: {_storage.BooksFolder}");


            try
            {
                if (!Directory.Exists(_storage.BooksFolder))
                {
                    _logger.Error(
                        "IMPORT",
                        $"Books folder not found: {_storage.BooksFolder}");

                    return;
                }


                var files = Directory.EnumerateFiles(
                    _storage.BooksFolder,
                    "*.fb2",
                    SearchOption.AllDirectories);


                foreach (var file in files)
                {
                    total++;


                    try
                    {
                        var fileName = Path.GetFileName(file);


                        _logger.Info(
                            "IMPORT",
                            $"Processing: {fileName}");


                        bool exists =
                            await _repository.ExistsAsync(file);


                        if (exists)
                        {
                            skipped++;


                            _logger.Info(
                                "IMPORT",
                                $"Already exists, skip: {fileName}");

                            continue;
                        }


                        _logger.Info(
                            "PARSER",
                            $"Reading metadata: {fileName}");


                        var metadata =
                            await _parser.ParseAsync(file);


                        _logger.Info(
                            "COVER",
                            $"Extracting cover: {fileName}");


                        var coverPath =
                            await _coverExtractor.ExtractAsync(file);


                        if (coverPath == null)
                        {
                            _logger.Info(
                                "COVER",
                                $"Cover not found: {fileName}");
                        }
                        else
                        {
                            _logger.Info(
                                "COVER",
                                $"Cover saved: {coverPath}");
                        }


                        var book = new Book
                        {
                            Id = Guid.NewGuid(),
                            Title = metadata.Title,
                            Author = metadata.Author,
                            FilePath = file,
                            CoverPath = coverPath,
                            Status = BookStatus.Visible,
                            AddedAt = DateTime.UtcNow
                        };


                        await _repository.AddAsync(book);


                        added++;


                        _logger.Info(
                            "IMPORT",
                            $"Book added: {book.Title} by {book.Author}");
                    }
                    catch (Exception ex)
                    {
                        failed++;


                        _logger.Error(
                            "IMPORT",
                            $"Failed import {file}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error(
                    "IMPORT",
                    $"Scanning failed: {ex.Message}");
            }


            var elapsed = DateTime.Now - startTime;


            _logger.Info(
                "IMPORT",
                $"Scan finished. Total: {total}, Added: {added}, Skipped: {skipped}, Failed: {failed}");


            _logger.Info(
                "IMPORT",
                $"Scan time: {elapsed.TotalMilliseconds} ms");
        }
    }
}
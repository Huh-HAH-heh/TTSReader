using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BookReader.Logging;

namespace BookReader.Services
{
    public class BookFinderService
    {
        private readonly Logger _logger;

        public BookFinderService(Logger logger)
        {
            _logger = logger;
        }


        public IEnumerable<string> FindFb2Files(string folder)
        {
            _logger.Info("FINDER", $"Start scanning folder: {folder}");


            if (!Directory.Exists(folder))
            {
                _logger.Info("FINDER", $"Folder not found: {folder}");
                return Enumerable.Empty<string>();
            }


            try
            {
                _logger.Info(
         "FINDER",
         $"Attributes: {File.GetAttributes(folder)}");

                var dirs = Directory.GetDirectories(folder);

                _logger.Info(
                    "FINDER",
                    $"Directories count: {dirs.Length}");

                var files = Directory.GetFiles(folder);

                _logger.Info(
                    "FINDER",
                    $"Direct files count: {files.Length}");

                foreach (var file in files)
                {
                    _logger.Info("FINDER", $"FILE: {file}");
                }

                _logger.Info("FINDER", "FB2 files found. Enumeration started");


                return files;
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.Error("FINDER",
                    $"Access denied while scanning folder: {folder}. {ex.Message}");

                return Enumerable.Empty<string>();
            }
            catch (Exception ex)
            {
                _logger.Error("FINDER",
                    $"Unexpected error while scanning folder: {folder}. {ex.Message}");

                return Enumerable.Empty<string>();
            }
        }
    }
}
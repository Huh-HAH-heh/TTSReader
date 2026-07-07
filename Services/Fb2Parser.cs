using System;
using System.Threading.Tasks;
using System.Xml.Linq;
using BookReader.Models;
using BookReader.Logging;

namespace BookReader.Services
{
    public class Fb2Parser
    {
        private readonly Logger _logger;


        public Fb2Parser(Logger logger)
        {
            _logger = logger;
        }


        public async Task<Fb2Metadata> ParseAsync(string filePath)
        {
            var startTime = DateTime.Now;


            _logger.Info(
                "PARSER",
                $"Start parsing: {filePath}");


            try
            {
                await Task.CompletedTask;


                if (string.IsNullOrWhiteSpace(filePath))
                {
                    _logger.Error(
                        "PARSER",
                        "File path is empty");

                    return new Fb2Metadata
                    {
                        Title = "Без названия",
                        Author = "Без автора"
                    };
                }


                var document = XDocument.Load(filePath);


                XNamespace fb =
                    "http://www.gribuser.ru/xml/fictionbook/2.0";


                var title = document
                    .Root?
                    .Element(fb + "description")?
                    .Element(fb + "title-info")?
                    .Element(fb + "book-title")?
                    .Value;


                var author = document
                    .Root?
                    .Element(fb + "description")?
                    .Element(fb + "title-info")?
                    .Element(fb + "author");


                var firstName = author?
                    .Element(fb + "first-name")?
                    .Value;


                var lastName = author?
                    .Element(fb + "last-name")?
                    .Value;


                var authorName =
                    $"{firstName} {lastName}".Trim();


                if (string.IsNullOrWhiteSpace(authorName))
                {
                    authorName = "Без автора";
                }


                if (string.IsNullOrWhiteSpace(title))
                {
                    title = "Без названия";
                }


                var result = new Fb2Metadata
                {
                    Title = title,
                    Author = authorName
                };


                var elapsed = DateTime.Now - startTime;


                _logger.Info(
                    "PARSER",
                    $"Parsed successfully: {result.Title} / {result.Author}");


                _logger.Info(
                    "PARSER",
                    $"Parsing time: {elapsed.TotalMilliseconds} ms");


                return result;
            }
            catch (System.Xml.XmlException ex)
            {
                _logger.Error(
                    "PARSER",
                    $"Invalid FB2 XML: {filePath}. {ex.Message}");


                return new Fb2Metadata
                {
                    Title = "Ошибка чтения",
                    Author = "Неизвестен"
                };
            }
            catch (Exception ex)
            {
                _logger.Error(
                    "PARSER",
                    $"Parsing failed: {filePath}. {ex.Message}");

                throw;
            }
        }
    }
}
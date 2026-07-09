using BookReader.Models;
using System.Xml;
using System.Xml.Linq;

using BookReader.Logging;
namespace BookReader.Services;

public class Fb2BookTextParser
{
    private readonly Logger _logger;
    public Fb2BookTextParser(Logger logger)
    {
        _logger = logger;
    }
    public BookDocument Parse(string filePath)
    {
        _logger.Error(
                        "TEXT_PARSER",
                          $"Начало парсинга: {filePath}");
        try
        {
            using var stream = File.OpenRead(filePath);

            var doc = XDocument.Load(stream);

            if (doc.Root == null)
                throw new XmlException("Некорректный XML.");

            if (doc.Root.Name.NamespaceName != "http://www.gribuser.ru/xml/fictionbook/2.0")
                throw new InvalidDataException("Файл не является FictionBook 2.0.");

            XNamespace ns = "http://www.gribuser.ru/xml/fictionbook/2.0";

            var body = doc.Root.Element(ns + "body");

            if (body == null)
                throw new XmlException("Отсутствует тег <body>.");

            BookDocument document = new()
            {
                Chapters = []
            };

            foreach (var section in body.Elements(ns + "section"))
            {
                Chapter chapter = new()
                {
                    Title = string.Empty,
                    Paragraphs = []
                };

                var title = section.Element(ns + "title");

                if (title != null)
                {
                    chapter.Title = string.Join(
                        " ",
                        title.Elements(ns + "p")
                             .Select(p => p.Value.Trim()));
                }



                foreach (var element in section.Elements())
                {
                    if (element.Name.LocalName == "title")
                        continue;

                    Paragraph paragraph = new()
                    {
                        Sentences = []
                    };

                    switch (element.Name.LocalName)
                    {
                        case "p":
                            paragraph.Type = ParagraphType.Paragraph;
                            break;

                        case "subtitle":
                            paragraph.Type = ParagraphType.Subtitle;
                            break;

                        case "cite":
                            paragraph.Type = ParagraphType.Cite;
                            break;

                        case "epigraph":
                            paragraph.Type = ParagraphType.Epigraph;
                            break;

                        case "poem":
                            paragraph.Type = ParagraphType.Poem;
                            break;

                        default:
                            continue;
                    }

                    string text = element.Value.Trim();

                    if (string.IsNullOrWhiteSpace(text))
                        continue;

                    paragraph.Sentences.Add(new Sentence
                    {
                        Text = text
                    });

                    chapter.Paragraphs.Add(paragraph);
                }
                document.Chapters.Add(chapter);
            }
            _logger.Info(
          "TEXT_PARSER",
          $"Парсинг завершён. Глав: {document.Chapters.Count}");
            return document;
        }
        catch (Exception ex)
        {
            _logger.Error(
          "TEXT_PARSER",
          $"Ошибка парсинга '{filePath}': {ex}");

            throw;

        }
    }
}
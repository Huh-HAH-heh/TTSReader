using System.Xml.Linq;

namespace BookReader.Services;

public class Fb2ReaderService
{
    public async Task<string> ReadAsync(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException(filePath);

        var xml = await File.ReadAllTextAsync(filePath);

        var document = XDocument.Parse(xml);

        var paragraphs = document
            .Descendants()
            .Where(x => x.Name.LocalName == "p")
            .Select(x => x.Value.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x));

        return string.Join(
            Environment.NewLine + Environment.NewLine,
            paragraphs);
    }
}
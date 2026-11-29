using System.Xml.Linq;

namespace BookReader.Services;

public class Fb2CoverExtractor
{
    public async Task<string?> ExtractAsync(string filePath)
    {
        var document = XDocument.Load(filePath);

        XNamespace fb = "http://www.gribuser.ru/xml/fictionbook/2.0";
        XNamespace link = "http://www.w3.org/1999/xlink";

        var coverId = document
            .Root?
            .Element(fb + "description")?
            .Element(fb + "title-info")?
            .Element(fb + "coverpage")?
            .Element(fb + "image")?
            .Attribute(link + "href")?
            .Value;

        if (string.IsNullOrWhiteSpace(coverId))
            return null;

        coverId = coverId.TrimStart('#');

        var binary = document
            .Root?
            .Elements(fb + "binary")
            .FirstOrDefault(x => (string?)x.Attribute("id") == coverId);

        var base64 = binary?.Value;

        if (string.IsNullOrWhiteSpace(base64))
            return null;

        byte[] imageBytes;

        try
        {
            imageBytes = Convert.FromBase64String(base64);
        }
        catch (FormatException)
        {
            return null;
        }

        var bookDirectory = Path.GetDirectoryName(filePath);

        if (string.IsNullOrWhiteSpace(bookDirectory))
            return null;

        var coversFolder = Path.Combine(bookDirectory, "Covers");
        var coverPath = Path.Combine(coversFolder, coverId);

        Directory.CreateDirectory(coversFolder);
        await File.WriteAllBytesAsync(coverPath, imageBytes);

        return coverPath;
    }
}

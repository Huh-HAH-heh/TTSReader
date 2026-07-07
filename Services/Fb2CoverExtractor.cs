
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BookReader.Services
{
    public class Fb2CoverExtractor
    {
        public async Task<string> ExtractAsync(string filePath)
        {
            await Task.CompletedTask;

            var document = XDocument.Load(filePath);

            XNamespace fb = "http://www.gribuser.ru/xml/fictionbook/2.0";
            XNamespace l = "http://www.w3.org/1999/xlink";

            var cover = document
                .Root?
                .Element(fb + "description")?
                .Element(fb + "title-info")?
                .Element(fb + "coverpage")?
                .Element(fb + "image")?
                .Attribute(l + "href")?
                .Value;
            if (cover == null)
                return null;
            cover = cover.TrimStart('#');
            var coversFolder = Path.Combine(
            Path.GetDirectoryName(filePath)!,"Covers");//создание папки с обложками 
            var coverPath = Path.Combine(coversFolder, cover);//к обложке
            Directory.CreateDirectory(coversFolder);
            var binary = document
            .Root?
            .Elements(fb + "binary")
            .FirstOrDefault(x =>
            (string?)x.Attribute("id") == cover);
            var base64 = binary?.Value;
            byte[] imageBytes = Convert.FromBase64String(base64);
            await File.WriteAllBytesAsync(coverPath, imageBytes);//сохранение
            return coverPath;//путь к обложке
        }


    }
}

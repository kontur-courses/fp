using System.Text;
using DocumentFormat.OpenXml.Packaging;

using TagsCloudVisualization.Interface;

namespace TagsCloudContainer.FileReaders;

public class DocxFileReader : IFileReader
{
    public Result<string> ReadAllText(string filePath)
    {
        return Result<string>.Of(() =>
        {
            using (WordprocessingDocument doc = WordprocessingDocument.Open(filePath, true))
            {
                var body = doc.MainDocumentPart?.Document.Body;
                if (body == null)
                    return string.Empty;

                var sb = new StringBuilder();

                foreach (var part in body) sb.Append(part.InnerText + '\n');
                return sb.ToString();
            }
        }, $"Не удалось прочитать файл {filePath} и " +
           $"проверьте, что он не занят другой программой и имеет формат .docx");
    }
}
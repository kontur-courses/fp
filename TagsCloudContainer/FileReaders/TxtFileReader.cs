using TagsCloudVisualization.Interface;
using System.IO;

namespace TagsCloudContainer.FileReaders;

public class TxtFileReader : IFileReader
{
    public Result<string> ReadAllText(string filePath)
    {
        return Result<string>.Of(() =>
            {
                return File.ReadAllText(filePath);
            }, $"Не удалось прочитать файл {filePath} и " +
               $"проверьте, что он не занят другой программой и имеет формат .txt");
    }
}
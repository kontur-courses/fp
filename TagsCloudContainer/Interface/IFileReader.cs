using TagsCloudContainer;

namespace TagsCloudVisualization.Interface;

public interface IFileReader
{
    Result<string> ReadAllText(string filePath);
}
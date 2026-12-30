using TagsCloudResult;

namespace TagsCloudContainer.Core.Abstractions;

public interface ITextSource
{
    Result<IEnumerable<string>> GetLines(string path);
}
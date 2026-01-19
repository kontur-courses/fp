using TagsCloudContainer.Classes;

namespace TagsCloudContainer;

public interface IWordSource
{
    Result<List<string>> GetWords();
}
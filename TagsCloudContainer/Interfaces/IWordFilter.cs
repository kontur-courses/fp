using TagsCloudContainer.Classes;

namespace TagsCloudContainer;

public interface IWordFilter
{
    Result<IEnumerable<string>> Filter(IEnumerable<string> words, string excludedWordsFilePath = null);
}
using TagsCloudResult;

namespace TagsCloudContainer.Core.Abstractions;

public interface IWordsPreprocessor
{
    IEnumerable<string> Prepare(IEnumerable<string> words);
}
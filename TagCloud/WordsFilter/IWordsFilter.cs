using TagCloud.Utility;

namespace TagCloud.WordsFilter;

public interface IWordsFilter
{
    // Applying some function on list of words
    Result<List<string>> ApplyFilter(List<string> words);
}
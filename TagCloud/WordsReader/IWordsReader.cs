using TagCloud.Utility;

namespace TagCloud.WordsReader;

public interface IWordsReader
{
    // Reads words from filestream
    Result<List<string>> ReadWords();
}
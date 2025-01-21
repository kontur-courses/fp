using FPTool;

namespace TagCloud.WordsReader;

public interface IWordsReader
{
    Result<List<string>> ReadWords();
}
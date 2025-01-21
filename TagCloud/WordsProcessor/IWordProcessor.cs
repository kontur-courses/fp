using TagCloud.Models;

namespace TagCloud.WordsProcessor
{
    public interface IWordProcessor
    {
        Result<IEnumerable<Word>> GetProcessedData(IEnumerable<string> wordsData, IEnumerable<string> boringWords);
    }
}

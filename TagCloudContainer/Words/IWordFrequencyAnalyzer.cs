namespace TagCloudContainer;

public interface IWordFrequencyAnalyzer
{
    Result<Dictionary<string, int>> GetFrequencies(IEnumerable<string> words);
}
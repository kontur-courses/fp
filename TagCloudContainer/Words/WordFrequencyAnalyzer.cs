namespace TagCloudContainer;

public class WordFrequencyAnalyzer : IWordFrequencyAnalyzer
{
    public Result<Dictionary<string, int>> GetFrequencies(IEnumerable<string> words)
    {
        if (words == null)
            return Result<Dictionary<string, int>>.Failure(
                "Нечего анализировать: список слов пуст."
            );

        var result = words
            .GroupBy(w => w)
            .ToDictionary(g => g.Key, g => g.Count());

        return Result<Dictionary<string, int>>.Success(result);
    }
}
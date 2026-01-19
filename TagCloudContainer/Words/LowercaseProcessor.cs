namespace TagCloudContainer;

public class LowercaseProcessor : IWordProcessor
{
    public Result<IEnumerable<string>> Process(IEnumerable<string> words)
    {
        if (words == null)
            return Result<IEnumerable<string>>.Failure(
                "Входной список слов пуст."
            );

        return Result<IEnumerable<string>>.Success(
            words.Select(w => w.ToLowerInvariant())
        );
    }
}
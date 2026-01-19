namespace TagCloudContainer;

public class BoringWordFilter : IWordProcessor
{
    private readonly HashSet<string> _boringWords;

    public BoringWordFilter(IEnumerable<string> boringWords)
    {
        _boringWords = new HashSet<string>(boringWords.Select(w => w.ToLowerInvariant()));
    }

    public Result<IEnumerable<string>> Process(IEnumerable<string> words)
    {
        if (words == null)
            return Result<IEnumerable<string>>.Failure(
                "Список слов для фильтрации пуст."
            );

        try
        {
            var result = words
                .Where(word => !_boringWords.Contains(word.ToLowerInvariant()))
                .ToList();

            return Result<IEnumerable<string>>.Success(result);
        }
        catch (Exception ex)
        {
            // защита на случай неожиданных проблем
            return Result<IEnumerable<string>>.Failure(
                $"Ошибка при фильтрации скучных слов: {ex.Message}"
            );
        }
    }
}
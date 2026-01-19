namespace TagCloudContainer;

public class TxtFileReader : IFileReader
{
    public Result<IEnumerable<string>> ReadAllWords(string filePath)
    {
        if (!File.Exists(filePath))
            return Result<IEnumerable<string>>.Failure(
                $"Файл '{filePath}' не найден. Проверьте путь."
            );

        try
        {
            var lines = File.ReadAllLines(filePath)
                .Where(l => !string.IsNullOrWhiteSpace(l));

            return Result<IEnumerable<string>>.Success(lines);
        }
        catch (UnauthorizedAccessException)
        {
            return Result<IEnumerable<string>>.Failure(
                $"Нет доступа к файлу '{filePath}'."
            );
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<string>>.Failure(
                $"Не удалось прочитать файл: {ex.Message}"
            );
        }
    }
}
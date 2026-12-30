using TagsCloudContainer.Core.Abstractions;
using TagsCloudResult;

namespace TagsCloudContainer.Core.WordSources;

public class TxtTextSource : ITextSource
{
    public Result<IEnumerable<string>> GetLines(string path)
    {
        var validationResult = ValidatePath(path);
        if (!validationResult.IsSuccess)
            return Result.Fail<IEnumerable<string>>(validationResult.Error);

        return ReadLines(path);
    }

    private static Result<bool> ValidatePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return Result.Fail<bool>("Путь к файлу не указан. Используйте -i <path>, например: -i input.txt");

        var invalidChars = Path.GetInvalidPathChars();
        if (path.IndexOfAny(invalidChars) >= 0)
            return Result.Fail<bool>($"Некорректный путь к файлу '{path}': путь содержит недопустимые символы");

        if (!File.Exists(path))
            return Result.Fail<bool>($"Файл '{path}' не найден. Проверьте путь");

        return Result.Ok(true);
    }

    private static Result<IEnumerable<string>> ReadLines(string path)
    {
        try
        {
            return Result.Ok<IEnumerable<string>>(File.ReadLines(path).ToList());
        }
        catch (Exception ex) when (ex is FileNotFoundException or UnauthorizedAccessException
            or IOException or NotSupportedException)
        {
            return Result.Fail<IEnumerable<string>>(GetFileSystemErrorMessage(path, ex));
        }
        catch (Exception ex)
        {
            return Result.Fail<IEnumerable<string>>($"Не удалось прочитать файл '{path}': {ex.Message}");
        }
    }

    private static string GetFileSystemErrorMessage(string path, Exception ex) => ex switch
    {
        FileNotFoundException => $"Файл '{path}' не найден (возможно, был удалён или перемещён). Проверьте путь",

        UnauthorizedAccessException => $"Нет доступа к файлу '{path}'. Проверьте права на чтение",

        IOException ioEx => $"Не удалось прочитать файл. Закройте файл и попробуйте снова '{path}': {ioEx.Message}",

        NotSupportedException => $"Используйте полный путь, например: C:\\folder\\file.txt. '{path}'",

        _ => $"Не удалось открыть файл '{path}': {ex.Message}"
    };
}
using TagsCloudContainer.Core.Abstractions;
using TagsCloudResult;

namespace TagsCloudContainer.Core.WordSources;

public class FileTextSource : ITextSource
{
    private readonly Dictionary<string, ITextSource> sources;

    public FileTextSource(DocTextSource docSource, TxtTextSource txtSource)
    {
        sources = new Dictionary<string, ITextSource>(StringComparer.OrdinalIgnoreCase)
        {
            ["docx"] = docSource,
            ["doc"] = docSource,
            ["txt"] = txtSource,
        };
    }

    public Result<IEnumerable<string>> GetLines(string path)
    {
        var validationResult = ValidatePath(path);
        if (!validationResult.IsSuccess)
            return Result.Fail<IEnumerable<string>>(validationResult.Error);

        var extension = Path.GetExtension(path).TrimStart('.');

        if (!sources.TryGetValue(extension, out var source))
            return Result.Fail<IEnumerable<string>>(
                $"Формат '.{extension}' не поддерживается. " +
                $"Доступные форматы: {string.Join(", ", sources.Keys)}");

        return source.GetLines(path);
    }

    private static Result<bool> ValidatePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return Result.Fail<bool>("Путь к файлу не указан. Используйте -i <path>, например: -i input.txt");

        var invalidChars = Path.GetInvalidPathChars();
        if (path.IndexOfAny(invalidChars) >= 0)
            return Result.Fail<bool>($"Некорректный путь к файлу '{path}': путь содержит недопустимые символы");

        return Result.Ok(true);
    }
}
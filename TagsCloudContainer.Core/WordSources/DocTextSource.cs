using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using TagsCloudContainer.Core.Abstractions;
using TagsCloudResult;

namespace TagsCloudContainer.Core.WordSources;

public class DocTextSource : ITextSource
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
            return Result.Fail<bool>("Путь к файлу не указан. Используйте -i <path>, например: -i input.docx");

        var invalidChars = Path.GetInvalidPathChars();
        if (path.IndexOfAny(invalidChars) >= 0)
            return Result.Fail<bool>($"Некорректный путь к файлу '{path}': путь содержит недопустимые символы");

        if (!File.Exists(path))
            return Result.Fail<bool>($"Файл '{path}' не найден. Проверьте путь");

        return Result.Ok(true);
    }

    private static Result<IEnumerable<string>> ReadLines(string path)
    {
        var openResult = OpenDocument(path);
        if (!openResult.IsSuccess)
            return Result.Fail<IEnumerable<string>>(openResult.Error);

        using var document = openResult.GetValueOrThrow();

        var extractResult = ExtractLines(document, path);
        if (!extractResult.IsSuccess)
            return Result.Fail<IEnumerable<string>>(extractResult.Error);

        return extractResult;
    }

    private static Result<WordprocessingDocument> OpenDocument(string path)
    {
        try
        {
            return Result.Ok(WordprocessingDocument.Open(path, false));
        }
        catch (Exception ex) when (ex is FileNotFoundException or UnauthorizedAccessException
            or IOException or NotSupportedException)
        {
            return Result.Fail<WordprocessingDocument>(GetFileSystemErrorMessage(path, ex));
        }
        catch (Exception ex) when (ex is OpenXmlPackageException or FileFormatException)
        {
            return Result.Fail<WordprocessingDocument>(GetFormatErrorMessage(path, ex));
        }
        catch (Exception ex)
        {
            return Result.Fail<WordprocessingDocument>($"Не удалось открыть файл '{path}': {ex.Message}");
        }
    }

    private static string GetFileSystemErrorMessage(string path, Exception ex) => ex switch
    {
        FileNotFoundException => $"Файл '{path}' не найден (возможно, был удалён или перемещён). Проверьте путь",

        UnauthorizedAccessException => $"Нет доступа к файлу '{path}'. Проверьте права на чтение",

        IOException ioEx => $"Не удалось прочитать файл. Закройте файл и попробуйте снова '{path}': {ioEx.Message}",

        NotSupportedException => $"Используйте полный путь, например: C:\\folder\\file.docx. '{path}'",

        _ => $"Не удалось открыть файл '{path}': {ex.Message}"
    };

    private static string GetFormatErrorMessage(string path, Exception ex) => ex switch
    {
        OpenXmlPackageException => $"Файл '{path}' повреждён или не является документом Word (.docx): {ex.Message}",

        FileFormatException => $"Файл '{path}' имеет неверный формат (ожидается .docx): {ex.Message}. ",

        _ =>$"Не удалось открыть файл '{path}': {ex.Message}"
    };

    private static Result<IEnumerable<string>> ExtractLines(WordprocessingDocument document, string path)
    {
        try
        {
            var body = document.MainDocumentPart?.Document.Body;
            if (body == null)
                return Result.Ok<IEnumerable<string>>(Array.Empty<string>());

            return Result.Ok<IEnumerable<string>>(body.Descendants<Paragraph>().Select(p => p.InnerText).ToList());
        }
        catch (Exception ex)
        {
            return Result.Fail<IEnumerable<string>>(
                $"Не удалось извлечь текст из документа '{path}': {ex.Message}");
        }
    }
}
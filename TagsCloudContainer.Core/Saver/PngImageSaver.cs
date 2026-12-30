using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using TagsCloudContainer.Core.Abstractions;
using TagsCloudResult;


namespace TagsCloudContainer.Core.Saver;

public class PngImageSaver : IImageSaver
{
    public Result Save(Bitmap bitmap, string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return Result.Fail("Путь для сохранения изображения не указан");

        var invalidChars = Path.GetInvalidPathChars();
        if (path.IndexOfAny(invalidChars) >= 0)
            return Result.Fail($"Путь содержит недопустимые символы '{path}': ");

        var ensureDirResult = EnsureDirectory(path);
        if (!ensureDirResult.IsSuccess)
            return Result.Fail(ensureDirResult.Error);

        return SaveBitmap(bitmap, path);
    }

    private static Result EnsureDirectory(string filePath)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (string.IsNullOrEmpty(directory) || Directory.Exists(directory))
            return Result.Ok(true);

        try
        {
            Directory.CreateDirectory(directory);
            return Result.Ok(true);
        }
        catch (UnauthorizedAccessException)
        {
            return Result.Fail($"Нет прав на создание директории для '{filePath}'");
        }
        catch (IOException ex)
        {
            return Result.Fail($"Не удалось создать директорию для '{filePath}': {ex.Message}");
        }
    }

    private static Result SaveBitmap(Bitmap bitmap, string path)
    {
        try
        {
            bitmap.Save(path, ImageFormat.Png);
            return Result.Ok(true);
        }
        catch (UnauthorizedAccessException)
        {
            return Result.Fail($"Нет доступа для записи в '{path}'. Проверьте права на запись");
        }
        catch (IOException ex)
        {
            return Result.Fail($"Не удалось сохранить изображение в '{path}'. Попробуйте снова: {ex.Message}");
        }
        catch (ExternalException ex)
        {
            return Result.Fail($"Проверьте, что диск не заполнен и файл не занят: {ex.Message}");
        }
    }
}
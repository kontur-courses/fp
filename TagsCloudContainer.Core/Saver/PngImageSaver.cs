using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using TagsCloudContainer.Core.Abstractions;
using TagsCloudResult;


namespace TagsCloudContainer.Core.Saver;

public class PngImageSaver : IImageSaver
{
    public Result<bool> Save(Bitmap bitmap, string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return Result.Fail<bool>("Путь для сохранения изображения не указан");

        var invalidChars = Path.GetInvalidPathChars();
        if (path.IndexOfAny(invalidChars) >= 0)
            return Result.Fail<bool>($"Путь содержит недопустимые символы '{path}': ");

        var ensureDirResult = EnsureDirectory(path);
        if (!ensureDirResult.IsSuccess)
            return Result.Fail<bool>(ensureDirResult.Error);

        return SaveBitmap(bitmap, path);
    }

    private static Result<bool> EnsureDirectory(string filePath)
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
            return Result.Fail<bool>($"Нет прав на создание директории для '{filePath}'");
        }
        catch (IOException ex)
        {
            return Result.Fail<bool>($"Не удалось создать директорию для '{filePath}': {ex.Message}");
        }
    }

    private static Result<bool> SaveBitmap(Bitmap bitmap, string path)
    {
        try
        {
            bitmap.Save(path, ImageFormat.Png);
            return Result.Ok(true);
        }
        catch (UnauthorizedAccessException)
        {
            return Result.Fail<bool>($"Нет доступа для записи в '{path}'. Проверьте права на запись");
        }
        catch (IOException ex)
        {
            return Result.Fail<bool>($"Не удалось сохранить изображение в '{path}'. Попробуйте снова: {ex.Message}");
        }
        catch (ExternalException ex)
        {
            return Result.Fail<bool>($"Проверьте, что диск не заполнен и файл не занят: {ex.Message}");
        }
    }
}
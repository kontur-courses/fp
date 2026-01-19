using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace TagCloudContainer;

public class TagCloudRenderer : ICloudVisualizer
{
    public Result<string> Render(IEnumerable<Tag> tags, TagCloudSettings settings)
    {
        if (tags == null)
            return Result<string>.Failure(
                "Нет данных для отрисовки облака тегов."
            );

        if (string.IsNullOrWhiteSpace(settings.OutputFilePath))
            return Result<string>.Failure(
                "Не задан путь для сохранения изображения."
            );

        try
        {
            using var bitmap = new Bitmap(
                settings.ImageWidth,
                settings.ImageHeight
            );

            using var graphics = Graphics.FromImage(bitmap);
            graphics.Clear(settings.BackgroundColor);

            foreach (var tag in tags)
            {
                var drawResult = DrawTag(graphics, tag);
                if (!drawResult.IsSuccess)
                    return Result<string>.Failure(drawResult.Error!);
            }

            bitmap.Save(settings.OutputFilePath, ImageFormat.Png);

            return Result<string>.Success(settings.OutputFilePath);
        }
        catch (ArgumentException)
        {
            return Result<string>.Failure(
                "Ошибка создания изображения. Проверьте размер и формат."
            );
        }
        catch (ExternalException)
        {
            return Result<string>.Failure(
                "Не удалось сохранить изображение. Проверьте путь и доступ."
            );
        }
        catch (Exception ex)
        {
            return Result<string>.Failure(
                $"Неизвестная ошибка при отрисовке: {ex.Message}"
            );
        }
    }

    private static Result<bool> DrawTag(Graphics graphics, Tag tag)
    {
        try
        {
            using var font = new Font(
                FontFamily.GenericSansSerif,
                tag.FontSize,
                FontStyle.Regular,
                GraphicsUnit.Pixel
            );

            using var brush = new SolidBrush(tag.Color);

            graphics.DrawString(
                tag.Word,
                font,
                brush,
                tag.Rectangle.Location
            );

            return Result<bool>.Success(true);
        }
        catch (ArgumentException)
        {
            return Result<bool>.Failure(
                $"Шрифт с размером {tag.FontSize} не найден в системе."
            );
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure(
                $"Ошибка отрисовки слова '{tag.Word}': {ex.Message}"
            );
        }
    }
}
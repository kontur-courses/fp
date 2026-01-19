using System.Drawing;

namespace TagCloudContainer;

public class TextMeasurer : ITextMeasurer
{
    public Result<Size> Measure(string text, int fontSize)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Result<Size>.Failure(
                "Нельзя измерить пустую строку."
            );

        if (fontSize <= 0)
            return Result<Size>.Failure(
                "Размер шрифта должен быть положительным."
            );

        try
        {
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);

            using var font = new Font(
                FontFamily.GenericSansSerif,
                fontSize,
                FontStyle.Regular,
                GraphicsUnit.Pixel
            );

            var size = graphics.MeasureString(text, font);

            if (size.Width <= 0 || size.Height <= 0)
                return Result<Size>.Failure(
                    $"Некорректный размер текста '{text}'."
                );

            return Result<Size>.Success(Size.Ceiling(size));
        }
        catch (ArgumentException)
        {
            return Result<Size>.Failure(
                $"Шрифт с размером {fontSize} не найден в системе."
            );
        }
        catch (Exception ex)
        {
            return Result<Size>.Failure(
                $"Ошибка измерения текста '{text}': {ex.Message}"
            );
        }
    }
}
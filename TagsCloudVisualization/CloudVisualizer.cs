using System.Drawing;
using System.Drawing.Imaging;
using TagsCloudResult;

namespace TagsCloudVisualization;

public static class CloudVisualizer
{
    private const int ImagePadding = 20;
    private const int CenterPointRadius = 3;
    private const int ColorAlpha = 150;

    public static Result<bool> SaveToFile(IEnumerable<Rectangle> rectangles, Point center, string path)
    {
        var validationResult = ValidateInput(rectangles, path);
        if (!validationResult.IsSuccess)
            return Result.Fail<bool>(validationResult.Error);

        var rectangleList = rectangles.ToList();

        var boundsResult = GetBounds(rectangleList);
        if (!boundsResult.IsSuccess)
            return Result.Fail<bool>(boundsResult.Error);

        var bounds = boundsResult.GetValueOrThrow();

        var bitmapResult = CreateBitmap(bounds);
        if (!bitmapResult.IsSuccess)
            return Result.Fail<bool>(bitmapResult.Error);

        using var bitmap = bitmapResult.GetValueOrThrow();

        var drawResult = DrawCloud(bitmap, rectangleList, center, bounds);
        if (!drawResult.IsSuccess)
            return Result.Fail<bool>(drawResult.Error);

        return SaveBitmap(bitmap, path);
    }

    private static Result<bool> ValidateInput(IEnumerable<Rectangle> rectangles, string path)
    {
        if (rectangles == null)
            return Result.Fail<bool>("Список прямоугольников не задан");

        if (string.IsNullOrWhiteSpace(path))
            return Result.Fail<bool>("Путь для сохранения изображения не указан");

        return Result.Ok(true);
    }

    private static Result<Rectangle> GetBounds(IReadOnlyList<Rectangle> rectangles)
    {
        if (rectangles.Count == 0)
            return Result.Fail<Rectangle>(
                "Нельзя визуализировать пустой список прямоугольников. " +
                "Сначала добавьте хотя бы один прямоугольник через PutNextRectangle");

        var boundsResult = Result.Of( () => GetCloudBounds(rectangles, ImagePadding),
            "Не удалось вычислить границы облака");
        if (!boundsResult.IsSuccess)
            return boundsResult;

        var bounds = boundsResult.GetValueOrThrow();
        if (bounds.Width <= 0 || bounds.Height <= 0)
            return Result.Fail<Rectangle>(
                $"Некорректные размеры изображения: {bounds.Width}x{bounds.Height}. " +
                "Проверьте прямоугольники");

        return Result.Ok(bounds);
    }

    private static Result<Bitmap> CreateBitmap(Rectangle bounds) =>
        Result.Of( () => new Bitmap(bounds.Width, bounds.Height),
            $"Не удалось создать изображение {bounds.Width}x{bounds.Height}");

    private static Result<bool> DrawCloud( Bitmap bitmap, IReadOnlyList<Rectangle> rectangles, Point center,
        Rectangle bounds)
    {
        var graphicsResult = Result.Of( () => Graphics.FromImage(bitmap),
            "Не удалось создать графический контекст");

        if (!graphicsResult.IsSuccess)
            return Result.Fail<bool>(graphicsResult.Error);

        using var graphics = graphicsResult.GetValueOrThrow();
        graphics.Clear(Color.White);

        DrawCenter(graphics, center, bounds.Location);
        DrawRectangles(graphics, rectangles, bounds.Location);

        return Result.Ok(true);
    }

    private static Result<bool> SaveBitmap(Bitmap bitmap, string path)
    {
        return Result.Of( () =>
            {
                var directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                bitmap.Save(path, ImageFormat.Png);
                return true;
            },
            $"Не удалось сохранить изображение в '{path}'");
    }

    private static Rectangle GetCloudBounds(IReadOnlyList<Rectangle> rectangles, int padding)
    {
        var minX = rectangles.Min(r => r.Left) - padding;
        var minY = rectangles.Min(r => r.Top) - padding;
        var maxX = rectangles.Max(r => r.Right) + padding;
        var maxY = rectangles.Max(r => r.Bottom) + padding;

        return new Rectangle(minX, minY, maxX - minX, maxY - minY);
    }

    private static void DrawCenter(Graphics graphics, Point center, Point offset)
    {
        using var brush = new SolidBrush(Color.Red);
        graphics.FillEllipse(
            brush,
            center.X - offset.X - CenterPointRadius,
            center.Y - offset.Y - CenterPointRadius,
            CenterPointRadius * 2,
            CenterPointRadius * 2);
    }

    private static void DrawRectangles(
        Graphics graphics, IReadOnlyList<Rectangle> rectangles, Point offset)
    {
        var random = new Random();

        foreach (var rectangle in rectangles)
        {
            var shiftedRect = new Rectangle(
                rectangle.X - offset.X,
                rectangle.Y - offset.Y,
                rectangle.Width,
                rectangle.Height);

            DrawRectangle(graphics, shiftedRect, random);
        }
    }

    private static void DrawRectangle(Graphics graphics, Rectangle rect, Random random)
    {
        var color = Color.FromArgb(
            ColorAlpha,
            random.Next(256),
            random.Next(256),
            random.Next(256));

        using var fillBrush = new SolidBrush(color);
        graphics.FillRectangle(fillBrush, rect);

        using var pen = new Pen(Color.Black, 1);
        graphics.DrawRectangle(pen, rect);
    }
}
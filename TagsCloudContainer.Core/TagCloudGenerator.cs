using System.Drawing;
using TagsCloudContainer.Core.Abstractions;
using TagsCloudVisualization;
using TagsCloudResult;

namespace TagsCloudContainer;

public class TagCloudGenerator
{
    private const int MaxWordsCount = 100;
    private const int FontSizeMultiplier = 50;

    private readonly ITextSource textSource;
    private readonly IWordsSplitter wordsSplitter;
    private readonly IEnumerable<IWordsPreprocessor> preprocessors;
    private readonly IPainter painter;
    private readonly ICircularCloudLayouter layouter;

    public TagCloudGenerator(
        ITextSource textSource,
        IWordsSplitter wordsSplitter,
        IEnumerable<IWordsPreprocessor> preprocessors,
        IPainter painter,
        ICircularCloudLayouter layouter)
    {
        this.textSource = textSource;
        this.wordsSplitter = wordsSplitter;
        this.preprocessors = preprocessors;
        this.painter = painter;
        this.layouter = layouter;
    }

    public Result<Bitmap> Generate(string inputPath, int width, int height, Font font)
    {
        if (width <= 0 || height <= 0)
            return Result.Fail<Bitmap>(
                $"Размер изображения должен быть положительным, получено: {width}x{height}");

        if (font == null)
            return Result.Fail<Bitmap>("Шрифт не задан");

        var frequencyResult = CalculateFrequencies(inputPath);
        if (!frequencyResult.IsSuccess)
            return Result.Fail<Bitmap>(frequencyResult.Error);

        var frequency = frequencyResult.GetValueOrThrow();
        if (frequency.Count == 0)
            return Result.Fail<Bitmap>("В тексте не найдено ни одного осмысленного слова");

        return DrawCloud(frequency, width, height, font);
    }

    private Result<Dictionary<string, int>> CalculateFrequencies(string inputPath)
    {
        var linesResult = textSource.GetLines(inputPath);
        if (!linesResult.IsSuccess)
            return Result.Fail<Dictionary<string, int>>(linesResult.Error);

        var words = wordsSplitter.Split(linesResult.GetValueOrThrow());
        foreach (var preprocessor in preprocessors)
            words = preprocessor.Prepare(words);

        var frequencies = new Dictionary<string, int>();
        foreach (var word in words)
            frequencies[word] = frequencies.GetValueOrDefault(word) + 1;

        var top = new Dictionary<string, int>();
        foreach (var pair in frequencies.OrderByDescending(x => x.Value).Take(MaxWordsCount))
            top[pair.Key] = pair.Value;

        return Result.Ok(top);
    }

    private Result<Bitmap> DrawCloud(Dictionary<string, int> frequency, int width, int height, Font font)
    {
        var bitmapResult = Result.Of( () => new Bitmap(width, height),
            $"Не удалось создать изображение {width}x{height}. Проверьте размеры");
        if (!bitmapResult.IsSuccess)
            return bitmapResult;

        var bitmap = bitmapResult.GetValueOrThrow();
        var graphicsResult = Result.Of( () => Graphics.FromImage(bitmap),
            "Не удалось создать графический контекст для изображения");
        if (!graphicsResult.IsSuccess)
            return CleanupAndFail(bitmap, graphicsResult.Error);

        using var graphics = graphicsResult.GetValueOrThrow();
        graphics.Clear(Color.White);
        graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

        var maxFrequency = frequency.Values.Max();

        foreach (var (word, count) in frequency)
        {
            var drawResult = DrawWord(graphics, word, count, maxFrequency, width, height, font);
            if (!drawResult.IsSuccess)
                return CleanupAndFail(bitmap, drawResult.Error);
        }

        return Result.Ok(bitmap);
    }

    private Result<bool> DrawWord(Graphics graphics, string word, int count, int maxFrequency,int width, int height,
        Font font)
    {
        var layoutResult = PrepareWordLayout(graphics, word, count, maxFrequency, width, height, font);
        if (!layoutResult.IsSuccess)
            return Result.Fail<bool>(layoutResult.Error);

        var (wordFont, rectangle) = layoutResult.GetValueOrThrow();

        using (wordFont)
        {
            return RenderWord(graphics, word, wordFont, rectangle, count, maxFrequency);
        }
    }

    private Result<(Font WordFont, Rectangle Rectangle)> PrepareWordLayout(Graphics graphics, string word, int count,
        int maxFrequency, int width, int height, Font font)
    {
        var fontSize = font.Size + (count * FontSizeMultiplier / maxFrequency);
        var wordFontResult = Result.Of( () => new Font(font.FontFamily, fontSize, font.Style),
            $"Не удалось создать шрифт '{font.FontFamily}' размером {fontSize}");
        if (!wordFontResult.IsSuccess)
            return Result.Fail<(Font, Rectangle)>(wordFontResult.Error);
        var wordFont = wordFontResult.GetValueOrThrow();
        var sizeResult = Result.Of( () => graphics.MeasureString(word, wordFont), $"Не удалось измерить слово '{word}'");
        if (!sizeResult.IsSuccess)
        {
            wordFont.Dispose();
            return Result.Fail<(Font, Rectangle)>(sizeResult.Error);
        }
        var size = sizeResult.GetValueOrThrow();
        var rectangleSize = new Size((int)Math.Ceiling(size.Width), (int)Math.Ceiling(size.Height));
        var rectangleResult = layouter.PutNextRectangle(rectangleSize);
        if (!rectangleResult.IsSuccess)
        {
            wordFont.Dispose();
            return Result.Fail<(Font, Rectangle)>(rectangleResult.Error);
        }
        var rectangle = rectangleResult.GetValueOrThrow();
        if (!IsInsideBounds(rectangle, width, height))
        {
            wordFont.Dispose();
            return Result.Fail<(Font, Rectangle)>($"Облако тегов не влезло на изображение {width}x{height}");
        }
        return Result.Ok((wordFont, rectangle));
    }

    private Result<bool> RenderWord(Graphics graphics, string word, Font wordFont, Rectangle rectangle, int count,
        int maxFrequency)
    {
        var brushResult = Result.Of( () => new SolidBrush(painter.GetColor(count, maxFrequency)),
            $"Не удалось создать кисть для слова '{word}'");
        if (!brushResult.IsSuccess)
            return Result.Fail<bool>(brushResult.Error);

        using var brush = brushResult.GetValueOrThrow();
        var drawResult = Result.Of( () =>
            {
                graphics.DrawString(word, wordFont, brush, rectangle.X, rectangle.Y);
                return true;
            },
            $"Не удалось нарисовать слово '{word}'");

        return drawResult;
    }

    private static bool IsInsideBounds(Rectangle rectangle, int width, int height) =>
        rectangle.X >= 0 && rectangle.Y >= 0 &&
        rectangle.Right <= width && rectangle.Bottom <= height;

    private static Result<Bitmap> CleanupAndFail(Bitmap bitmap, string error)
    {
        bitmap.Dispose();
        return Result.Fail<Bitmap>(error);
    }
}
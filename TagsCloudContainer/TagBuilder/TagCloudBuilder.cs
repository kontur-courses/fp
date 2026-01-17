using System.Drawing;
using System.Drawing.Text;
using TagsCloudContainer.TagsCloudVisualization.CircularCloudLayouter;
using TagsCloudContainer.TagsCloudVisualization.Render;

namespace TagsCloudContainer.TagBuilder;

public class TagCloudBuilder(ICloudLayouter layouter, TagCloudSettings settings) : ITagCloudBuilder
{
    public Result<List<Tag>> GetTagCloud(
        Dictionary<string, int> frequency,
        int? tagCount = null,
        int minFontSize = 10,
        int maxFontSize = 60)
    {
        if (frequency.Count == 0)
            return Result.Fail<List<Tag>>("Частотный словарь пуст");

        if (maxFontSize < minFontSize)
            return Result.Fail<List<Tag>>("maxFontSize должен быть больше minFontSize");

        if (tagCount is < 0)
            return Result.Fail<List<Tag>>("tagCount не может быть отрицательным");

        var sortedWords = frequency
            .OrderByDescending(p => p.Value)
            .Take(tagCount ?? frequency.Count)
            .ToList();

        var tags = new List<Tag>();

        using var tmpBitmap = new Bitmap(1, 1);
        using var graphics = Graphics.FromImage(tmpBitmap);
        graphics.TextRenderingHint = TextRenderingHint.AntiAlias;

        foreach (var word in sortedWords)
        {
            var fontSizeResult = CreateFontSize(word, minFontSize, maxFontSize, sortedWords);
            if (!fontSizeResult.IsSuccess)
                return Result.Fail<List<Tag>>(fontSizeResult.Error);

            var rectResult = layouter.PutNextRectangle(fontSizeResult.Value);
            if (!rectResult.IsSuccess)
                return Result.Fail<List<Tag>>($"Не удалось разместить тег '{word.Key}': {rectResult.Error}");

            tags.Add(new Tag(word.Key, rectResult.Value));
        }

        return Result.Ok(tags);
    }

    private Size CalculateTextSize(Graphics graphics, string text, int fontSize)
    {
        using var font = new Font(settings.FontName, fontSize, settings.FontStyle);
        var textSize = graphics.MeasureString(text, font);
        return new Size((int)Math.Ceiling(textSize.Width), (int)Math.Ceiling(textSize.Height));
    }

    private Result<Size> CreateFontSize(
        KeyValuePair<string, int> word,
        int minFontSize, int maxFontSize,
        List<KeyValuePair<string, int>> sortedWords)
    {
        var maxFreq = sortedWords.First().Value;
        var minFreq = sortedWords.Last().Value;

        var normalizedFreq = (maxFreq - minFreq) > 0
            ? (double)(word.Value - minFreq) / (maxFreq - minFreq)
            : 0.0;

        var fontSize = (int)(minFontSize + normalizedFreq * (maxFontSize - minFontSize));

        try
        {
            using var tmpBitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(tmpBitmap);
            return Result.Ok(CalculateTextSize(graphics, word.Key, fontSize));
        }
        catch (Exception ex)
        {
            return Result.Fail<Size>($"Ошибка шрифта '{settings.FontName}' для слова '{word.Key}': {ex.Message}");
        }
    }
}
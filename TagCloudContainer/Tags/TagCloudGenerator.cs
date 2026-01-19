using System.Drawing;

namespace TagCloudContainer;

public class TagCloudGenerator
{
    private readonly TagCloudSettings _settings;
    private readonly IFileReader _fileReader;
    private readonly IWordProcessor _wordProcessor;
    private readonly IWordFrequencyAnalyzer _frequencyAnalyzer;
    private readonly ICloudLayouter _layouter;
    private readonly ICloudVisualizer _visualizer;
    private readonly IPalette _palette;
    private readonly IFontSizeStrategy _fontSizeStrategy;
    private readonly ITextMeasurer _textMeasurer;

    public TagCloudGenerator(
        TagCloudSettings settings,
        IFileReader fileReader,
        IWordProcessor wordProcessor,
        IWordFrequencyAnalyzer frequencyAnalyzer,
        ICloudLayouter layouter,
        ICloudVisualizer visualizer,
        IPalette palette,
        IFontSizeStrategy fontSizeStrategy,
        ITextMeasurer textMeasurer)
    {
        _settings = settings;
        _fileReader = fileReader;
        _wordProcessor = wordProcessor;
        _frequencyAnalyzer = frequencyAnalyzer;
        _layouter = layouter;
        _visualizer = visualizer;
        _palette = palette;
        _fontSizeStrategy = fontSizeStrategy;
        _textMeasurer = textMeasurer;
    }

    public Result<IReadOnlyList<Tag>> Generate()
    {
        var settings = ValidateSettings();
        if (!settings.IsSuccess)
            return Result<IReadOnlyList<Tag>>.Failure(settings.Error!);

        var words = ReadAndProcessWords();
        if (!words.IsSuccess) return Failure(words);

        var frequencies = AnalyzeFrequencies(words.Value!);
        if (!frequencies.IsSuccess) return Failure(frequencies);

        var tags = BuildTags(frequencies.Value!);
        if (!tags.IsSuccess) return Failure(tags);

        var shifted = AdjustLayout(tags.Value!);
        if (!shifted.IsSuccess) return Failure(shifted);

        return Render(shifted.Value!);
    }
    
    private static Result<IReadOnlyList<Tag>> Failure<T>(Result<T> result)
        => Result<IReadOnlyList<Tag>>.Failure(result.Error!);
    
    private Result<IEnumerable<string>> ReadAndProcessWords()
    {
        var raw = _fileReader.ReadAllWords(_settings.InputFilePath);
        if (!raw.IsSuccess)
            return Result<IEnumerable<string>>.Failure(raw.Error!);

        return _wordProcessor.Process(raw.Value!);
    }


    private Result<Dictionary<string, int>> AnalyzeFrequencies(IEnumerable<string> words)
    {
        var result = _frequencyAnalyzer.GetFrequencies(words);
        if (!result.IsSuccess)
            return result;

        if (result.Value!.Count == 0)
            return Result<Dictionary<string, int>>.Failure(
                "Входной файл не содержит слов."
            );

        return result;
    }
    
    private Result<List<Tag>> BuildTags(Dictionary<string, int> frequencies)
    {
        if (_palette is GradientPalette gradient)
            gradient.SetMaxFrequency(frequencies.Values.Max());

        var tags = new List<Tag>();

        foreach (var (word, frequency) in frequencies.OrderByDescending(p => p.Value))
        {
            var fontSize = _fontSizeStrategy.GetFontSize(frequency);

            var sizeResult = _textMeasurer.Measure(word, fontSize);
            if (!sizeResult.IsSuccess)
                return Result<List<Tag>>.Failure(sizeResult.Error!);

            var rectResult = _layouter.PutNextRectangle(sizeResult.Value!);
            if (!rectResult.IsSuccess)
                return Result<List<Tag>>.Failure(rectResult.Error!);

            tags.Add(new Tag(
                Word: word,
                FontSize: fontSize,
                Rectangle: rectResult.Value!,
                Color: _palette.GetColor(word, frequency)
            ));
        }

        return Result<List<Tag>>.Success(tags);
    }
    
    private Result<List<Tag>> AdjustLayout(List<Tag> tags)
    {
        var bounds = CalculateBoundingBox(tags);
        var padding = 20;

        if (bounds.Width + padding * 2 <= 0 ||
            bounds.Height + padding * 2 <= 0)
        {
            return Result<List<Tag>>.Failure(
                "Размер облака некорректен."
            );
        }

        _settings.ImageWidth = bounds.Width + padding * 2;
        _settings.ImageHeight = bounds.Height + padding * 2;

        var offset = new Point(
            -bounds.Left + padding,
            -bounds.Top + padding
        );

        return Result<List<Tag>>.Success(
            ShiftTags(tags, offset)
        );
    }

    private Result<IReadOnlyList<Tag>> Render(List<Tag> tags)
    {
        var result = _visualizer.Render(tags, _settings);
        if (!result.IsSuccess)
            return Result<IReadOnlyList<Tag>>.Failure(result.Error!);

        return Result<IReadOnlyList<Tag>>.Success(tags);
    }


    private static Size EstimateSize(string word, int fontSize)
    {
        var width = word.Length * fontSize;
        var height = fontSize + 4;

        return new Size(width, height);
    }
    
    public static Rectangle CalculateBoundingBox(IEnumerable<Tag> tags)
    {
        var rectangles = tags.Select(t => t.Rectangle).ToList();

        var left   = rectangles.Min(r => r.Left);
        var top    = rectangles.Min(r => r.Top);
        var right  = rectangles.Max(r => r.Right);
        var bottom = rectangles.Max(r => r.Bottom);

        return Rectangle.FromLTRB(left, top, right, bottom);
    }

    public static List<Tag> ShiftTags(
        IEnumerable<Tag> tags,
        Point offset)
    {
        return tags
            .Select(t => t with
            {
                Rectangle = new Rectangle(
                    new Point(
                        t.Rectangle.X + offset.X,
                        t.Rectangle.Y + offset.Y
                    ),
                    t.Rectangle.Size)
            })
            .ToList();
    }

    
    private Result<bool> ValidateSettings()
    {
        if (_settings.ImageWidth <= 0 || _settings.ImageHeight <= 0)
            return Result<bool>.Failure(
                "Размер изображения должен быть положительным."
            );

        if (string.IsNullOrWhiteSpace(_settings.FontFamily))
            return Result<bool>.Failure(
                "Имя шрифта не задано."
            );

        return Result<bool>.Success(true);
    }
}

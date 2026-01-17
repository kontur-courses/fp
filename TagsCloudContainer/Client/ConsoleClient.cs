using System.Drawing;
using System.Drawing.Imaging;
using CommandLine;
using TagsCloudContainer.TagsCloudVisualization.Render;

namespace TagsCloudContainer.Client;

public class ConsoleClient(ITagCloudService service)
{
    public int Run(string[] args)
    {
        return Parser.Default
            .ParseArguments<GenerateOptions>(args)
            .MapResult(RunGenerate, _ => 1);
    }

    public int RunGenerate(GenerateOptions options)
    {
        var inputFile = Path.Combine("..", "..", "..", "SourceFile", options.InputFilePath);


        var settings = CreateValidatedSettings(options, inputFile);

        if (!settings.IsSuccess)
        {
            Console.WriteLine($"Ошибка настроек: {settings.Error}");
            return 1;
        }

        var fullOutputPath = Path.GetFullPath(options.OutputFilePath);

        var result = service.GenerateTagCloud(inputFile, fullOutputPath, settings.Value);

        result.Match(
            bitmap => SaveSuccess(bitmap, fullOutputPath),
            error => ReportError()
        );

        return result.IsSuccess ? 0 : 1;
    }

    public static Result<TagCloudSettings> CreateValidatedSettings(GenerateOptions options, string inputFilePath)
    {
        if (options.TagCount <= 0)
            return Result.Fail<TagCloudSettings>("TagsCount должен быть больше 0");
        if (options.MinFontSize <= 0)
            return Result.Fail<TagCloudSettings>("MinFontSize должен быть больше 0");
        if (options.MaxFontSize <= options.MinFontSize)
            return Result.Fail<TagCloudSettings>(
                $"MaxFontSize ({options.MaxFontSize}) должен быть больше MinFontSize ({options.MinFontSize})");
        if (options.MinWordLength < 1)
            return Result.Fail<TagCloudSettings>("MinWordLength должен быть не менее 1");
        if (!File.Exists(inputFilePath))
            return Result.Fail<TagCloudSettings>(
                $"Файл не найден: '{options.InputFilePath}'. " +
                "Поместите файл в папку SourceFile/ или укажите правильный путь с -i");
        var settings = new TagCloudSettings
        {
            TagsCount = options.TagCount,
            MinFontSize = options.MinFontSize,
            MaxFontSize = options.MaxFontSize,
            ExcludeWords = options.ExcludeWords?.ToArray() ?? [],
            MinWordLength = options.MinWordLength
        };

        return Result.Ok(settings);
    }

    private static int SaveSuccess(Bitmap bitmap, string path)
    {
        try
        {
            bitmap.Save(path, ImageFormat.Png);
            Console.WriteLine($"Создано: {path}");
            bitmap.Dispose();
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка сохранения: {ex.Message}");
            bitmap.Dispose();
            return 1;
        }
    }

    private static int ReportError()
    {
        Console.WriteLine("error");
        return 1;
    }
}
using System.Drawing;
using System.Drawing.Imaging;
using CommandLine;
using TagsCloudContainer.TagsCloudVisualization.Render;


namespace TagsCloudContainer.Client;

public class ConsoleClient(ITagCloudService service)
{
    public Result<int> Run(string[] args)
    {
        return Parser.Default
            .ParseArguments<GenerateOptions>(args)
            .MapResult(
                RunGenerate,
                invalid => PrintHelpAndExit(invalid)
            );
    }

    public Result<int> RunGenerate(GenerateOptions options)
    {
        var inputFile = Path.Combine("..", "..", "..", "SourceFile", options.InputFilePath);

        return CreateValidatedSettings(options, inputFile)
            .Then(settings => GenerateAndSave(service, inputFile, options.OutputFilePath, settings))
            .Match(
                exitCode => Result.Ok(exitCode),
                error =>
                {
                    ReportError(error);
                    PrintHelp(error);
                    return Result.Ok(1);
                }
            );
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

        FontStyle fontStyle;
        if (!Enum.TryParse(options.FontStyle, true, out fontStyle))
            return Result.Fail<TagCloudSettings>($"Неверный FontStyle '{options.FontStyle}'");

        var settings = new TagCloudSettings
        {
            TagsCount = options.TagCount,
            MinFontSize = options.MinFontSize,
            MaxFontSize = options.MaxFontSize,
            ExcludeWords = options.ExcludeWords?.ToArray() ?? [],
            MinWordLength = options.MinWordLength,
            FontName = options.FontName,
            FontStyle = fontStyle
        };

        return Result.Ok(settings);
    }

    private static Result<int> GenerateAndSave(
        ITagCloudService service,
        string inputFile,
        string outputPath,
        TagCloudSettings settings)
    {
        var fullOutputPath = Path.GetFullPath(outputPath);

        return service.GenerateTagCloud(inputFile, fullOutputPath, settings)
            .Then(bitmap => SaveImage(bitmap, fullOutputPath));
    }

    private static Result<int> SaveImage(Bitmap bitmap, string path)
    {
        return Result.OfAction(
            () =>
            {
                bitmap.Save(path, ImageFormat.Png);
                Console.WriteLine($"Облако тегов создано: {path}");
                bitmap.Dispose();
            },
            $"Ошибка сохранения изображения '{path}'"
        ).Then(_ => 0);
    }

    private static Result<int> PrintHelpAndExit(IEnumerable<Error> errors)
    {
        Console.WriteLine("\n📖 Использование:");
        Console.WriteLine("  program.exe -i input.txt -o output.png [опции]");
        Console.WriteLine("\n📋 Опции:");
        Console.WriteLine("  -i, --input     Путь к входному файлу");
        Console.WriteLine("  -o, --output    Путь к выходному изображению");
        Console.WriteLine("  -c, --count     Количество тегов (по умолчанию 100)");
        Console.WriteLine("  -fs, --min-size Минимальный размер шрифта (по умолчанию 10)");
        Console.WriteLine("  -f, --font      Название шрифта (по умолчанию Arial)");
        Console.WriteLine("  -h, --help      Показать справку");
        return Result.Ok(1);
    }

    private static void ReportError(string error)
    {
        Console.WriteLine($"{error}");
    }

    private static void PrintHelp(string error)
    {
        Console.WriteLine("Как исправить:");

        if (error.Contains("Файл не найден") || error.Contains("SourceFile"))
        {
            Console.WriteLine("Создайте папку SourceFile/ и поместите туда input.txt");
            Console.WriteLine("Или используйте: program.exe -i \"путь/к/файлу.txt\"");
        }

        if (error.Contains("mystem") || error.Contains("MYSTEM"))
            Console.WriteLine("Скачайте mystem.exe в папку с программой");

        if (error.Contains("шрифт") || error.Contains("Font"))
            Console.WriteLine("Проверьте установку шрифта или используйте: -f Arial");

        if (error.Contains("разместить") || error.Contains("влезло"))
        {
            Console.WriteLine("Увеличьте размер изображения через настройки");
            Console.WriteLine("Уменьшите количество тегов: -c 50");
        }

        if (error.Contains("MaxFontSize") || error.Contains("MinFontSize"))
            Console.WriteLine("Проверьте параметры шрифта: -fs 10 -f 60");
    }
}
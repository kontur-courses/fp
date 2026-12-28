using Autofac;
using CommandLine;
using System.Drawing;
using TagsCloudContainer.Core;
using TagsCloudContainer.Core.Abstractions;
using TagsCloudContainer.Core.Factories;
using TagsCloudContainer.Core.Painters;
using TagsCloudResult;

namespace TagsCloudContainer;

public static class Program
{
    public static void Main(string[] args)
    {
        Parser.Default.ParseArguments<Options>(args)
            .WithParsed(RunApp);
    }

    private static void RunApp(Options options)
    {
        var result = GenerateCloud(options);
        if (!result.IsSuccess)
        {
            Console.Error.WriteLine($"Ошибка: {result.Error}");
            return;
        }

        Console.WriteLine($"Generated: {result.GetValueOrThrow()}");
    }

    private static Result<string> GenerateCloud(Options options)
    {
        return options.GetFullInputPath()
            .Bind(inputPath => options.GetFullOutputPath()
            .Bind(outputPath => GenerateAndSave(options, inputPath, outputPath)));
    }

    private static Result<string> GenerateAndSave(
        Options options, string inputPath, string outputPath)
    {
        var fontResult = FontHelper.CreateFont(options.FontFamily, options.FontSize);
        if (!fontResult.IsSuccess)
            return Result.Fail<string>(fontResult.Error);
        using var font = fontResult.GetValueOrThrow();

        var painterResult = ResolvePainter(options);
        if (!painterResult.IsSuccess)
            return Result.Fail<string>(painterResult.Error);

        var container = BuildContainer(options, inputPath, painterResult.GetValueOrThrow());
        using var scope = container.BeginLifetimeScope();

        var bitmapResult = GenerateBitmap(scope, options, inputPath, font);
        if (!bitmapResult.IsSuccess)
            return Result.Fail<string>(bitmapResult.Error);
        using var bitmap = bitmapResult.GetValueOrThrow();

        var saveResult = SaveBitmap(scope, bitmap, outputPath);
        if (!saveResult.IsSuccess)
            return Result.Fail<string>(saveResult.Error);

        return Result.Ok(outputPath);
    }

    private static IContainer BuildContainer(Options options, string inputPath, IPainter painter)
    {
        var settings = new GeneratorSettings
        {
            Painter = painter,
            TextSource = inputPath,
            TagCloudCenter = new Point(options.Width / 2, options.Height / 2)
        };

        var builder = new ContainerBuilder();
        builder.RegisterCoreDependencies(settings);
        return builder.Build();
    }

    private static Result<Bitmap> GenerateBitmap(ILifetimeScope scope, Options options, string inputPath, Font font)
    {
        var generator = scope.Resolve<TagCloudGenerator>();
        return generator.Generate(inputPath, options.Width, options.Height, font);
    }

    private static Result<bool> SaveBitmap(ILifetimeScope scope, Bitmap bitmap, string outputPath)
    {
        var saver = scope.Resolve<IImageSaver>();
        return saver.Save(bitmap, outputPath);
    }

    private static Result<IPainter> ResolvePainter(Options options)
    {
        var painterFactory = new PainterFactory(new IPainter[]
        {
            new RandomColorPainter(),
            new GradientColorPainter()
        });

        return painterFactory.GetPainter(options.PainterType, options.Color);
    }
}
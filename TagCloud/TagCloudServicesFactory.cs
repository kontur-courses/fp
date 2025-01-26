using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using Autofac;
using TagCloud.ColorSelectors;
using TagCloud.Excluders;
using TagCloud.TextHandlers;
using TagCloud.WordFilters;
using TagCloudApplication;
using TagCloudTests;
using System.Reflection;

namespace TagCloud;

[SuppressMessage("Interoperability", "CA1416:Проверка совместимости платформы")]
public static class TagCloudServicesFactory
{
    public static Result<ContainerBuilder> ConfigureService(Options options)
    {
        var builder = new ContainerBuilder();
        builder.RegisterInstance(new ConstantColorSelector(Color.Black));

        var colorSelector = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t.IsAssignableTo<IColorSelector>())
            .Select(assignableType => assignableType
                .GetMethod(nameof(IColorSelector.CreateFromOptions),
                    BindingFlags.Static | BindingFlags.Public)
                ?.Invoke(null, [options]))
            .FirstOrDefault(x => x != null, new ConstantColorSelector(Color.Black));
        builder.RegisterInstance(colorSelector!).As<IColorSelector>().SingleInstance();

        builder.RegisterType<TextMeasurer>().AsSelf().SingleInstance();
        builder.RegisterType<TagCloudGenerator>().AsSelf().SingleInstance();
        builder.Register<ICloudShaper>(provider =>
            SpiralCloudShaper.Create(new Point(0, 0), coefficient: options.Density)).SingleInstance();
        builder.RegisterType<CloudLayouter>().AsSelf().SingleInstance();

        var font =
            Result.Of(() => new Font(new FontFamily(options.Font), options.FontSize))
                .Then(font => builder.Register(_ => font).As<Font>().InstancePerLifetimeScope())
                .RefineError("Install this font or choose other one");
        var destination = options.DestinationPath.AsResult()
            .FailIfFalse(Directory.Exists)
            .Then(_ => builder.Register(provider => TagCloudDrawer.Create(
                    options.DestinationPath,
                    options.Name,
                    provider.Resolve<Font>(),
                    provider.Resolve<IColorSelector>()).Value
                ).As<ICloudDrawer>().SingleInstance()
            ).RefineError(
                $"Directory {options.DestinationPath} does not exist, create it or change path in configuration");


        var mystem = MyStemWordFilter.Create(options.MyStemExePath)
            .Then(stem => builder.RegisterInstance(stem).As<IWordFilter>().SingleInstance());

        var filestream = Result.Of(() => File.Open(options.SourcePath, FileMode.Open))
            .Then(stream => builder.Register(provider
                    => new FileTextHandler(stream: stream, filter: provider.Resolve<IWordFilter>()))
                .As<ITextHandler>().SingleInstance())
            .RefineError("Incorrect path to file with data");


        return builder
            .AsResult()
            .AddOtherPipelineError(filestream.Error)
            .AddOtherPipelineError(font.Error)
            .AddOtherPipelineError(mystem.Error)
            .AddOtherPipelineError(destination.Error);
    }

    public static Result<T> ConfigureServiceAndGet<T>(Options option)
    {
        return ConfigureService(option)
            .Then(builder => builder.Build())
            .Then(container => container.Resolve<T>());
    }
}
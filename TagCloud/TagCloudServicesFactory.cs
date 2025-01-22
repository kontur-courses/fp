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

public static class TagCloudServicesFactory
{
    public static Result<ContainerBuilder> ConfigureService(Options options)
    {
        var builder = new ContainerBuilder();


        foreach (var type in Assembly.GetExecutingAssembly()
                     .GetTypes()
                     .Where(t => t.IsAssignableTo<IColorSelector>())
                     .Select(assignableType =>
                     {
                         var result = assignableType
                             .GetMethod(nameof(IColorSelector.CreateFromOptions),
                                 BindingFlags.Static | BindingFlags.Public)
                             ?.Invoke(null, [options]);
                         if (result is not null)
                             builder.RegisterInstance(result).As<IColorSelector>().SingleInstance();
                         return assignableType;
                     }))
            builder.RegisterType<TagCloudGenerator>().AsSelf().SingleInstance();
        builder.Register<ICloudShaper>(provider =>
            SpiralCloudShaper.Create(new Point(0, 0), coefficient: options.Density)).SingleInstance();
        builder.RegisterType<CloudLayouter>().AsSelf().SingleInstance();
        var font = Result.Of(() => new Font(new FontFamily(options.Font), options.FontSize))
            .Then(font => builder.Register(_ => font).As<Font>().InstancePerLifetimeScope())
            .RefineError("Install this font or choose other one");


        builder.RegisterType<TextMeasurer>().AsSelf().SingleInstance();

        builder.RegisterType<MyStemWordFilter>().As<IWordFilter>().SingleInstance();


        var destanation = builder.Register(provider => TagCloudDrawer.Create(
                options.DestinationPath,
                options.Name,
                provider.Resolve<Font>(),
                provider.Resolve<IColorSelector>()
            ).Value).As<ICloudDrawer>().SingleInstance().AsResult()
            .FailIfFalse(_ => Directory.Exists(options.DestinationPath)).ReplaceError(err =>
                $"Directory {options.DestinationPath} does not exist, create it or change path in configuration");


        var filestream = Result.Of(() => File.Open(options.SourcePath, FileMode.Open))
            .Then(stream => builder
                .Register(provider =>
                    new FileTextHandler(
                        stream: stream,
                        filter: provider.Resolve<IWordFilter>()
                    )
                ).As<ITextHandler>().SingleInstance()).RefineError("Incorrect path to file with data");


        var result = builder
            .AsResult()
            .AddOtherPipelineError(filestream.Error)
            .AddOtherPipelineError(font.Error)
            .AddOtherPipelineError(destanation.Error);
        return result;
    }

    public static Result<T> ConfigureServiceAndGet<T>(Options option)
    {
        return ConfigureService(option)
            .Then(builder => builder.Build())
            .Then(container => container.Resolve<T>());
    }
}
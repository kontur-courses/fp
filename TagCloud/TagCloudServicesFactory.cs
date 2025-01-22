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
    public static ContainerBuilder ConfigureService(Options options)
    {
        var builder = new ContainerBuilder();
        builder.RegisterInstance(new ConstantColorSelector(Color.Black));

        var colorSelectorTypes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t.IsAssignableTo<IColorSelector>())
            .Where(type => type
                .GetMethod(nameof(IColorSelector.CreateFromOptions), BindingFlags.Static | BindingFlags.Public)
                ?.Invoke(null, new object[] { options }) is IColorSelector)
            .ToList();

        colorSelectorTypes.First(type =>
        {
            if (type.GetMethod(nameof(IColorSelector.CreateFromOptions),
                        BindingFlags.Static | BindingFlags.Public)
                    ?.Invoke(null, [options]) is IColorSelector instance)
            {
                builder.RegisterInstance(instance).As<IColorSelector>().SingleInstance();
            }

            return false;
        });
        builder.RegisterType<TagCloudGenerator>().AsSelf().SingleInstance();

        builder.Register<ICloudShaper>(provider =>
            SpiralCloudShaper.Create(new Point(0, 0), coefficient: options.Density)).SingleInstance();
        builder.RegisterType<CloudLayouter>().AsSelf().SingleInstance();
        var font = Result.Of(() => new Font(new FontFamily(options.Font), options.FontSize))
            .Then(font => builder.Register(_ => font).As<Font>().InstancePerLifetimeScope());


        builder.RegisterType<TextMeasurer>().AsSelf().SingleInstance();

        builder.Register(provider => TagCloudDrawer.Create(
            options.DestinationPath,
            options.Name,
            provider.Resolve<Font>(),
            provider.Resolve<IColorSelector>()
        ).Value).As<ICloudDrawer>().SingleInstance();


        builder.RegisterType<MyStemWordFilter>().As<IWordFilter>().SingleInstance();
        var filesteam = Result.Of(() => File.Open(options.SourcePath, FileMode.Open))
            .Then(stream => builder
                .Register(provider =>
                    new FileTextHandler(
                        stream: stream,
                        filter: provider.Resolve<IWordFilter>()
                    )
                ).As<ITextHandler>().SingleInstance());


        return builder;
    }

    public static Result<T> ConfigureServiceAndGet<T>(Options option)
    {
        var result = Result.Of(() => ConfigureService(option));
        if (!result.IsSuccess) return Result.Fail<T>(result.Error);
        using var container = result.Value.Build();
        return container.Resolve<T>();
    }
}
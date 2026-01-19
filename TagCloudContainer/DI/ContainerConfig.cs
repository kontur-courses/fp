using System.Drawing;
using Autofac;
using Autofac.Core;

namespace TagCloudContainer;

public class ContainerConfig
{
    public static IContainer Configure(TagCloudSettings settings)
    {
        var builder = new ContainerBuilder();

        builder.RegisterInstance(settings).AsSelf().SingleInstance();
        
        builder.RegisterType<TxtFileReader>().As<IFileReader>();
        
        builder.RegisterType<LowercaseProcessor>().Named<IWordProcessor>("baseProcessor");
        var boringWords = new[] { "и", "в", "на", "он", "она", "я", "мы", "к", "с", "же", "ли" };
        builder.Register(c => new BoringWordFilter(boringWords)).Named<IWordProcessor>("baseProcessor");
            
        builder.RegisterType<WordProcessingPipeline>()
            .As<IWordProcessor>()
            .InstancePerLifetimeScope() 
            .WithParameter(
                new ResolvedParameter(
                    (pi, ctx) => pi.ParameterType == typeof(IWordProcessor[]),
                    (pi, ctx) => ctx.ResolveKeyed<IEnumerable<IWordProcessor>>("baseProcessor").ToArray()
                )
            );
        
        builder.Register(c =>
            {
                var settings = c.Resolve<TagCloudSettings>();

                return new GridLayouterConfiguration
                {
                    CellWidth = 120,
                    CellHeight = 60,
                    Start = new Point(
                        settings.ImageWidth / 2,
                        settings.ImageHeight / 2
                    )
                };
            })
            .AsSelf()
            .SingleInstance();
            
        builder.RegisterType<WordFrequencyAnalyzer>().As<IWordFrequencyAnalyzer>();
        
        builder.RegisterType<GridCloudLayouter>()
            .As<ICloudLayouter>();

        // builder.RegisterType<CircularCloudLayouterAdapter>()
        //     .As<ICloudLayouter>();

        builder.RegisterInstance(new PaletteConfiguration()).AsSelf();
        
        builder.RegisterType<FrequencyBasedPalette>()
            .As<IPalette>();
        
        // builder.RegisterType<DefaultColorPalette>().As<IPalette>();
        //
        // builder.RegisterType<GradientPaletteConfiguration>()
        //     .AsSelf()
        //     .SingleInstance();

        // builder.RegisterType<GradientPalette>()
        //     .As<IPalette>();
        
        builder.RegisterType<TagCloudRenderer>().As<ICloudVisualizer>(); 
            
        builder.RegisterType<TagCloudGenerator>().AsSelf();
        builder.RegisterType<ConsoleAppRunner>().As<IApplicationRunner>();
        
        builder.RegisterType<LinearFontSizeStrategy>()
            .As<IFontSizeStrategy>()
            .SingleInstance();
        
        builder.RegisterType<TextMeasurer>()
            .As<ITextMeasurer>();
            
        return builder.Build();
    }
}
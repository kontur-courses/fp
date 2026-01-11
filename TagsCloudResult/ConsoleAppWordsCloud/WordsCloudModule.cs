using Autofac;
using WordsCloudGenerator;
using WordsCloudGenerator.layout;
using WordsCloudGenerator.visualization;
using WordsCloudGenerator.Words;
using WordsCloudGenerator.Words.WordsInterfaces;

namespace ConsoleAppWordsCloud;

public class WordsCloudModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<WordsSettings>();
        builder.RegisterType<LayoutSettings>();
        builder.RegisterType<VisualizationSettings>();

        builder.RegisterType<TextFileReader>()
            .As<IFileReader>();

        builder.RegisterType<WordNormalizer>()
            .As<IWordNormalizer>()
            .SingleInstance();

        builder.Register(c =>
            {
                var settings = c.Resolve<WordsSettings>();

                var stopWords = File.Exists(settings.StopWordsFilePath)
                    ? File.ReadAllLines(settings.StopWordsFilePath)
                    : StopWordsFilter.DefaultEnglishStopWords;

                return new StopWordsFilter(stopWords);
            })
            .As<IStopWordsFilter>()
            .SingleInstance();

        builder.Register(c =>
            {
                var settings = c.Resolve<WordsSettings>();
                var result = HunspellLemmatizer.Create(
                    settings.HunspellAffPath,
                    settings.HunspellDicPath);

                return !result.IsSuccess ? throw new InvalidOperationException(result.Error) : result.Value;
            })
            .As<ILemmatizer>()
            .SingleInstance();

        builder.RegisterType<CloudElementsBuilder>()
            .As<ICloudElementsBuilder>();

        builder.RegisterType<CloudLayouterFactory>()
            .As<ICloudLayouterFactory>();

        builder.RegisterType<CloudVisualizer>()
            .As<ICloudVisualizer>();

        builder.RegisterType<ImageFileSaver>()
            .As<IImageSaver>();

        builder.RegisterType<CloudGenerator>()
            .As<ICloudGenerator>();
    }
}

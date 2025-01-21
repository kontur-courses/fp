using Autofac;
using TagCloud.UI;
using TagCloud.CloudDrawer;
using TagCloud.Config;
using TagCloud.ReadWriter;
using TagCloud.TagCloudService;
using TagCloud.WordsProcessor;
using TagCloud.CloudLayouter;

var builder = new ContainerBuilder();

builder.RegisterType<AppConfig>().AsSelf().SingleInstance();

builder.RegisterType<ConsoleReadWriter>().As<IReadWriter>().SingleInstance();
builder.RegisterType<FileReader>().As<IFileReader>().SingleInstance();
builder.RegisterType<WordProcessor>().As<IWordProcessor>().SingleInstance();
builder.RegisterType<CircularCloudLayouter>().As<ICloudLayouter>().SingleInstance();
builder.RegisterType<TagCloudService>().As<ITagCloudService>().SingleInstance();
builder.RegisterType<CloudDrawer>().As<ICloudDrawer>().SingleInstance();

builder.RegisterType<ConsoleUI>().AsSelf().SingleInstance();

var container = builder.Build();

var ui = container.Resolve<ConsoleUI>();
ui.Start();
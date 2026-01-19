using Autofac;
using TagCloudContainer;

var settings = new TagCloudSettings();
    
using (var container = ContainerConfig.Configure(settings))
{
    var runner = container.Resolve<IApplicationRunner>();
    runner.Run();
}
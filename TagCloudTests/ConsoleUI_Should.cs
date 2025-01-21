using FakeItEasy;
using FluentAssertions;
using TagCloud.UI;
using TagCloud.CloudDrawer;
using TagCloud.Config;
using TagCloud.ReadWriter;
using TagCloud.TagCloudService;
using TagCloud;

namespace TagCloudTests
{
    [TestFixture]
    public class ConsoleUI_Should
    {
        private AppConfig appConfig;

        [SetUp]
        public void SetUp()
        {
            appConfig = new AppConfig();
        }

        [Test]
        public void ConsoleAPI_UseDefaultAppConfigTest()
        {
            var readWriterMock = A.Fake<IReadWriter>();
            var fileReaderMock = A.Fake<IFileReader>();
            var drawerMock = A.Fake<ICloudDrawer>();
            var tagCloudServiceMock = A.Fake<ITagCloudService>();

            A.CallTo(() => readWriterMock.ReadLine<string>(null, null))
                .WithAnyArguments()
                .Returns(string.Empty);

            A.CallTo(() => readWriterMock.ReadLine(Messages.UseDefaultConfig, Handlers.ParseCustomConfig))
                .Returns(HandlersConfig.SetDefaultConfig);

            var appConfig = new AppConfig();

            var api = new ConsoleUI(readWriterMock, drawerMock, tagCloudServiceMock, fileReaderMock, appConfig);

            api.Start();

            var defaultAppConfig = new AppConfig();

            appConfig.Should().BeEquivalentTo(defaultAppConfig);
        }
    }
}

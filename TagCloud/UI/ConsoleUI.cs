using System.Drawing;
using TagCloud.CloudDrawer;
using TagCloud.Config;
using TagCloud.ReadWriter;
using TagCloud.TagCloudService;

namespace TagCloud.UI
{
    public class ConsoleUI
    {
        private readonly IReadWriter readWriter;
        private readonly ICloudDrawer drawer;
        private readonly ITagCloudService tagCloudService;
        private readonly IFileReader fileReader;

        private AppConfig appConfig;

        public ConsoleUI(IReadWriter reader, ICloudDrawer drawer, ITagCloudService tagCloudService, IFileReader fileReader, AppConfig appConfig)
        {
            this.readWriter = reader;
            this.drawer = drawer;
            this.tagCloudService = tagCloudService;
            this.fileReader = fileReader;

            this.appConfig = appConfig;
        }

        public void Start()
        {
            var wordsPath = readWriter.ReadLine(Messages.BeforeWordsDataInput, Handlers.GetPath);
            var boringPath = readWriter.ReadLine(Messages.BeforeBoringWordsDataInput, Handlers.GetPath);

            var set = readWriter.ReadLine<Action<AppConfig, IReadWriter>>(Messages.UseDefaultConfig, Handlers.ParseCustomConfig);

            set(appConfig, readWriter);

            var wordsData = fileReader.ReadDataFromFile(wordsPath);
            var boringWordsData = fileReader.ReadDataFromFile(boringPath);

            var saveResult = tagCloudService.GetWordTags(wordsData.Value, boringWordsData.Value)
                .Then(drawer.DrawWords)
                .Then(bmp => Result.OfAction(() => bmp.Save(Messages.Filename)))
                .OnFail(readWriter.WriteLine);

            if (saveResult.IsSuccess)
                readWriter.WriteLine(Messages.Success);
        }
    }
}

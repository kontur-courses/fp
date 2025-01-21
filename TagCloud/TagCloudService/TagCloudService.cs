using System.Collections.Generic;
using System.Drawing;
using TagCloud.CloudLayouter;
using TagCloud.Config;
using TagCloud.Models;
using TagCloud.WordsProcessor;

namespace TagCloud.TagCloudService
{
    public class TagCloudService : ITagCloudService
    {
        private readonly ICloudLayouter cloudLayouter;
        private readonly IWordProcessor wordProcessor;

        private readonly AppConfig appConfig;

        public TagCloudService(ICloudLayouter cloudLayouter, IWordProcessor wordProcessor, AppConfig appConfig)
        {
            this.cloudLayouter = cloudLayouter;
            this.wordProcessor = wordProcessor;

            this.appConfig = appConfig;
        }

        public Result<IEnumerable<WordTag>> GetWordTags(IEnumerable<string> wordsData, IEnumerable<string> boringWords)
        {
            return wordProcessor.GetProcessedData(wordsData, boringWords).Then(ConvertToWordTag);
        }

        private Result<IEnumerable<WordTag>> ConvertToWordTag(IEnumerable<Word> words)
        {
            var imageConfig = appConfig.ImageConfig;
            var fontConfig = appConfig.FontConfig;

            var rectangles = new List<RectangleF>();
            var wordTags = new List<WordTag>();

            var bitmap = new Bitmap(imageConfig.Width, imageConfig.Height);

            var graphics = Graphics.FromImage(bitmap);

            foreach (var word in words)
            {
                var font = new Font(fontConfig.FontFamily, word.FontSize, fontConfig.Style);

                var textSize = graphics.MeasureString(word.Content, font);

                var rectangleResult = cloudLayouter.GetPossibleNextRectangle(rectangles, textSize);

                var fitsIntoImage = FitsIntoImage(rectangleResult.Value, imageConfig.Width, imageConfig.Height);
                if (!rectangleResult.IsSuccess || !fitsIntoImage)
                    return Result.Fail<IEnumerable<WordTag>>(rectangleResult.Error)
                        .RefineError("Не удалось расположить слово");

                rectangles.Add(rectangleResult.Value);

                wordTags.Add(new WordTag(rectangleResult.Value, word.Content, font));
            }

            return wordTags;
        }

        private static bool FitsIntoImage(RectangleF rectangle, int imageWidth, int imageHeight)
        {
            return rectangle.X > 0 && rectangle.Width + rectangle.X <= imageWidth
                && rectangle.Y > 0 && rectangle.Height + rectangle.Y <= imageHeight;
        }
    }
}

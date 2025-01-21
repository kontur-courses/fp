using System.Drawing;
using TagCloud.Config;
using TagCloud.Models;

namespace TagCloud.CloudDrawer
{
    public class CloudDrawer : ICloudDrawer
    {
        private readonly AppConfig appConfig;

        public CloudDrawer(AppConfig appConfig)
        {
            this.appConfig = appConfig;
        }

        public Result<Bitmap> DrawWords(IEnumerable<WordTag> words)
        {
            var imageConfig = appConfig.ImageConfig;

            var bitmap = new Bitmap(imageConfig.Width, imageConfig.Height);

            var graphics = Graphics.FromImage(bitmap);

            graphics.Clear(imageConfig.Background);

            foreach (var word in words)
            {
                var colorResult = appConfig.GetNextColor();
                if (!colorResult.IsSuccess)
                    return Result.Fail<Bitmap>(colorResult.Error);

                var brush = new SolidBrush(colorResult.Value);
                graphics.DrawString(word.Content, word.Font, brush, word.Rectangle);
            }

            return bitmap;
        }
    }
}

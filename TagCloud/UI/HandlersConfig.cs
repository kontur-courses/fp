using System.Drawing;
using TagCloud.Config;
using TagCloud.ReadWriter;
using TagCloud.Models;

namespace TagCloud.UI
{
    public static class HandlersConfig
    {
        public static void SetDefaultConfig(AppConfig config, IReadWriter _)
        {
            config.CloudLayouterConfig = DefaultConfigs.DefaultCloudLayouterConfig;
            config.FontConfig = DefaultConfigs.DefaultFontConfig;
            config.ImageConfig = DefaultConfigs.DefaultImageConfig;
        }

        public static void SetCustomConfig(AppConfig config, IReadWriter readWriter)
        {
            config.CloudLayouterConfig = GetCustomCloudLayouterConfig(readWriter);
            config.FontConfig = GetCustomFontConfig(readWriter);
            config.ImageConfig = GetCustomImageConfig(readWriter);
        }

        private static ImageConfig GetCustomImageConfig(IReadWriter readWriter)
        {
            var width = readWriter.ReadLine(Messages.BeforeWidthInput, Handlers.ParseInt);

            var height = readWriter.ReadLine(Messages.BeforeHeightInput, Handlers.ParseInt);

            var background = readWriter.ReadLine(Messages.BeforeBackgroundInput, Handlers.GetColorFromName);

            var countColors = readWriter.ReadLine(Messages.CountWordsColors, Handlers.ParseInt);

            var wordsColors = new Color[countColors];
            for (int i = 0; i< countColors; i++)
                wordsColors[i] = readWriter.ReadLine(Messages.BeforeColorInput, Handlers.GetColorFromName);

            var colorScheme = readWriter.ReadLine(Messages.ColorSchemeInput, Handlers.ParseEnum<ColorScheme>);

            return new ImageConfig(width, height, background, wordsColors, colorScheme);
        }

        private static FontConfig GetCustomFontConfig(IReadWriter readWriter)
        {
            var fontFamily = readWriter.ReadLine(Messages.FontFamilyName, Handlers.GetFontFamilyName);

            var fontSize = readWriter.ReadLine(Messages.FontSize, Handlers.ParseInt);

            var fontStyle = readWriter.ReadLine(Messages.FontStyle, Handlers.ParseEnum<FontStyle>);

            return new FontConfig(fontFamily, fontSize, fontStyle);
        }

        private static CloudLayouterConfig GetCustomCloudLayouterConfig(IReadWriter readWriter)
        {
            var radius = readWriter.ReadLine(Messages.BeforeRadiusInput, Handlers.ParseInt);

            var deltaRadius = readWriter.ReadLine(Messages.BeforeRadiusDeltaInput, Handlers.ParseInt);

            var angle = readWriter.ReadLine(Messages.BeforeAngleInput, Handlers.ParseInt);

            var deltaAngle = readWriter.ReadLine(Messages.BeforeAngleDeltaInput, Handlers.ParseInt);

            return new CloudLayouterConfig(radius, deltaRadius, angle, deltaAngle);
        }
    }
}

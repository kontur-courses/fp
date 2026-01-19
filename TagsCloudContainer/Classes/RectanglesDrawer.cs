using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using TagsCloudContainer;
using TagsCloudContainer.Classes;

namespace TagsCloudVisualization;

sealed class RectanglesDrawer : IImageDrawer
{
    private IColorScheme _colorScheme;

    public RectanglesDrawer(IColorScheme colorScheme)
    {
        _colorScheme = colorScheme;
    }
    
    public Result<None> GenerateImage(ImageDrawerOptions options)
    {
        var validationResult = ValidateOptions(options);
        if (!validationResult.IsSuccess)
        {
            return validationResult;
        }
        
        return Result.OfAction(() => DrawImageInternal(options), "Failed to generate image");
    }
    
    private Result<None> ValidateOptions(ImageDrawerOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.PathToSave))
        {
            return Result.Fail<None>("pathToSave can not be null or empty");
        }

        if (!options.Rectangles.Any())
        {
            return Result.Fail<None>("rectangles can not be empty");
        }
        
        var availableFonts = GetAvailableFonts();
        if (!availableFonts.Contains(options.FontStyle, StringComparer.OrdinalIgnoreCase))
        {
            return Result.Fail<None>($"Font '{options.FontStyle}' not found");
        }
        
        return Result.Ok();
    }
    
    private void DrawImageInternal(ImageDrawerOptions options)
    {
        var imageSize = options.Size;
        var rectangles = options.Rectangles.ToList();
        var offsetX = 0;
        var offsetY = 0;

        using var bitmap = new Bitmap(imageSize.Width, imageSize.Height);
        using var graphics = Graphics.FromImage(bitmap);
        
        graphics.Clear(options.BackgroundColor);
        graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        for (int i = 0; i < rectangles.Count; i++)
        {
            var rectangle = rectangles[i].Rectangle;
            rectangle.Offset(offsetX, offsetY);

            var word = rectangles[i].Word;
            var fontSize = rectangles[i].FontSize;
            var fontColor = _colorScheme.GetColorForWord(word, fontSize, i, rectangles.Count);

            using var font = new Font(options.FontStyle, fontSize, FontStyle.Regular, GraphicsUnit.Pixel);
            using var textBrush = new SolidBrush(fontColor);

            var textSize = graphics.MeasureString(word, font);
            var textX = rectangle.X + (rectangle.Width - textSize.Width) / 2;
            var textY = rectangle.Y + (rectangle.Height - textSize.Height) / 2;

            graphics.DrawString(word, font, textBrush, textX, textY);
        }

        EnsureDirectoryExists(Path.GetDirectoryName(options.PathToSave));
        bitmap.Save(options.PathToSave, ImageFormat.Png);
    }
    
    private static void EnsureDirectoryExists(string directoryPath)
    {
        if (!string.IsNullOrEmpty(directoryPath) && !Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }
    }
    
    private static List<string> GetAvailableFonts()
    {
        var fonts = new List<string>();
        var installedFonts = new InstalledFontCollection();
    
        foreach (var fontFamily in installedFonts.Families)
        {
            fonts.Add(fontFamily.Name);
        }
    
        return fonts;
    }
}
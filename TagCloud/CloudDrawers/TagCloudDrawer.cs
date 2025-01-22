using System.Drawing;
using TagCloud.ColorSelectors;
using TagCloud.Extensions;
using TagCloudTests;

namespace TagCloud;

public class TagCloudDrawer : ICloudDrawer
{
    private readonly string path;
    private readonly IColorSelector selector;
    private readonly string name;
    private readonly Font font;

    private TagCloudDrawer(string path, string name, IColorSelector selector, Font font)
    {
        this.path = path;
        this.selector = selector;
        this.font = font;
        this.name = name;
    }

    public Result<None> Draw(List<TextRectangle> rectangles)
    {
        if (rectangles.Count == 0)
            return Result.Fail<None>("Empty rectangles list");

        var containingRect = rectangles
            .Select(r => r.Rectangle)
            .GetMinimalContainingRectangle();

        using var bitmap = new Bitmap(containingRect.Width + 2, containingRect.Height + 2);
        using var graphics = Graphics.FromImage(bitmap);

        graphics.DrawStrings(
            selector,
            rectangles
                .Select(rect => rect.OnLocation(-containingRect.X + rect.X, -containingRect.Y + rect.Y))
                .ToArray()
        );

        return SaveToFile(bitmap);
    }

    private Result<None> SaveToFile(Bitmap bitmap)
    {
        var pathToFile = Path.Combine(path, name);
        var result = Result.OfAction(() => bitmap.Save(pathToFile));
        Console.WriteLine($"Tag cloud visualization saved to file {path}");
        return result ;
    }

    public static Result<TagCloudDrawer> Create(string path, string name, Font font, IColorSelector selector)
    {
        return !Directory.Exists(path)
            ? Result.Fail<TagCloudDrawer>($"Directory {path} does not exist, create it or change path in configuration")
            : new TagCloudDrawer(path, name, selector, font);
    }
}
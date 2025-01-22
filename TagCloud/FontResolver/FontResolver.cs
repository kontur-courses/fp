using System.Drawing;
using TagCloudApplication;

namespace TagCloud;

public static class FontResolver
{
    public static Result<Font> ResolveFont(Options options)
    {
        try
        {
            return Result.Ok(new Font(new FontFamily(options.Font),options.FontSize));
        }
        catch (Exception e)
        {
            return Result.Fail<Font>($"Failed to load chosen font {e.Message}");
        }
    }
}
using SkiaSharp;
using TagCloud.CloudLayouter;
using TagCloud.Utility;
using TagCloud.Visualization.Settings;

namespace TagCloud.Visualization;

public class TagCloudBitmapGenerator(SKSizeI size, SKTypeface fontFamily, SKColor background, SKColor foreground, 
    ICloudLayouter layouter)
{
    public TagCloudBitmapGenerator(TagCloudBitmapGeneratorSettings settings, ICloudLayouter layouter) : 
        this(settings.Size, settings.FontFamily, settings.Background, settings.Foreground, layouter)
    { }
    
    public Result<SKBitmap> GenerateBitmap(List<WordTag> tags)
    {
        var paint = new SKPaint 
        { 
            Color = foreground,
            Style = SKPaintStyle.StrokeAndFill
        };
        
        var bitmap = size is {Width: > 0, Height: > 0 } ? 
            new SKBitmap(size.Width,  size.Height).AsResult() 
            : Result.Fail<SKBitmap>("Cannot generate bitmap with negative size");
        
        return bitmap.Then(b =>
        {
            var canvas = new SKCanvas(b);
            canvas.Clear(background);
            var result = ProcessTags(tags, canvas, paint)
                .FirstOrDefault(r => !r.IsSuccess, Result.Ok());
            return result.IsSuccess ? bitmap : Result.Fail<SKBitmap>(result.Error!);
        });
    }
    
    private Result<SKFont> BuildFont(int fontSize) =>
        fontSize > 0 
            ? new SKFont(fontFamily, fontSize).AsResult() 
            : Result.Fail<SKFont>("Cannot generate font with negative size"); 
    
    private Result<SKRect> FitsInRange(SKRect rect) => 
        new SKRect(SKPoint.Empty.X, SKPoint.Empty.Y, size.Width, size.Height).Contains(rect) 
            ? Result.Ok(rect) 
            : Result.Fail<SKRect>("Cannot fit in the given size");
    
    private Result<None> DrawTag(SKFont font, WordTag tag, SKCanvas canvas, SKPaint paint) => 
        font.AsResult()
            .Then(f => MeasureWord(tag.Word, f))
            .Then(layouter.PutNextRectangle)
            .Then(FitsInRange)
            .Then(r => canvas.DrawText(tag.Word, r.Left, r.Top + font.Metrics.CapHeight, font, paint));
    
    private IEnumerable<Result<None>> ProcessTags(List<WordTag> tags, SKCanvas canvas, SKPaint paint) => 
        tags.Select(t => BuildFont(t.FontSize).Then(f => DrawTag(f, t, canvas, paint)));
    
    private static SKSize MeasureWord(string word, SKFont font)
    {
        font.MeasureText(word, out var bounds);
        return new SKSize(bounds.Width, bounds.Height);
    }
}
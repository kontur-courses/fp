using SkiaSharp;
using TagCloud.Utility;

namespace TagCloud.CloudLayouter;

public interface ICloudLayouter
{
    public Result<SKRect> PutNextRectangle(SKSize rectangleSize);
}
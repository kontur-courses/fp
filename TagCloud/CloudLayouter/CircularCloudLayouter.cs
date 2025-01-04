using SkiaSharp;
using TagCloud.CloudLayouter.Settings;
using TagCloud.PointsGenerator;
using TagCloud.Utility;

namespace TagCloud.CloudLayouter;

public class CircularCloudLayouter(SKPoint center, double radius = 1, double angleOffset = 0.5) : ICloudLayouter
{
    private readonly List<SKRect> rectangles = [];
    private readonly Result<SpiralPointsGenerator> pointsGenerator = SpiralPointsGenerator
        .Create(center, radius, angleOffset);
    
    public SKPoint Center => center;

    public CircularCloudLayouter(CircularCloudLayouterSettings settings) : this(settings.Center, settings.Radius,
        settings.AngleOffset)
    { }

    public Result<SKRect> PutNextRectangle(SKSize rectangleSize) =>
        pointsGenerator
            .Then(g => TryPutNextRect(g, rectangleSize))
            .RefineError("Couldn't create SpiralPointsGenerator");

    private SKRect TryPutNextRect(SpiralPointsGenerator generator, SKSize rectangleSize)
    {
        while (true)
        {
            var rectanglePosition = generator.GetNextPoint();
            var rectangle = CreateRectangleWithCenter(rectanglePosition, rectangleSize);

            if (rectangles.Any(rectangle.IntersectsWith)) continue;
            
            rectangles.Add(rectangle);
            
            return rectangle;
        } 
    }

    private static SKRect CreateRectangleWithCenter(SKPoint center, SKSize rectangleSize)
    {
        var left = center.X - rectangleSize.Width / 2;
        var top = center.Y - rectangleSize.Height / 2;
        
        return new SKRect(left, top, left + rectangleSize.Width, top + rectangleSize.Height);
    }
}
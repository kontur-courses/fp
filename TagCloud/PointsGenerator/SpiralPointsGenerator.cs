using SkiaSharp;
using TagCloud.Utility;

namespace TagCloud.PointsGenerator;

public class SpiralPointsGenerator : IPointsGenerator
{
    private readonly double angleOffset;
    private readonly double radius;
    private readonly SKPoint start;
    private double angle;
    
    public static Result<SpiralPointsGenerator> Create(SKPoint start, double radius, double angleOffset)
    {
         if (radius <= 0)
             return Result.Fail<SpiralPointsGenerator>($"radius must be greater than 0, but was {radius}");
         if (angleOffset <= 0)
             return Result.Fail<SpiralPointsGenerator>($"angleOffset must be greater than 0, but was {angleOffset}"); 
         
         return new SpiralPointsGenerator(start, radius, angleOffset).AsResult();
    }

    private SpiralPointsGenerator(SKPoint start, double radius, double angleOffset)
    {
        this.angleOffset = angleOffset * Math.PI / 180;
        this.radius = radius;
        this.start = start;
    }

    public SKPoint GetNextPoint()
    {
        var nextPoint = GetPointByPolarCords();
        angle += angleOffset;
        return nextPoint;
    }

    private SKPoint GetPointByPolarCords()
    {
        var offsetPerRadian = radius / (2 * Math.PI);
        var radiusVector =  offsetPerRadian * angle;
        
        var x = (int)Math.Round(radiusVector * Math.Cos(angle) + start.X);
        var y = (int)Math.Round(radiusVector * Math.Sin(angle) + start.Y);

        return new SKPoint(x, y);
    }
}
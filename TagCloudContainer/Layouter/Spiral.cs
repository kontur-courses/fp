using System.Drawing;

namespace TagCloudContainer;

public class Spiral
{
    private readonly Point _center;
    private double _angle;
    private readonly SpiralConfiguration _config;

    public Spiral(Point center, SpiralConfiguration? config = null)
    {
        _center = center;
        _config = config ?? new SpiralConfiguration();
        _angle = _config.StartAngle;
    }

    public IEnumerable<Point> GetPoints()
    {
        while (true)
        {
            var radius = _config.Step * _angle;
            var x = _center.X + (int)(radius * Math.Cos(_angle));
            var y = _center.Y + (int)(radius * Math.Sin(_angle));

            yield return new Point(x, y);

            _angle += _config.Step;
        }
    }
}

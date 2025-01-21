using System.Drawing;

namespace TagCloud.CloudLayouter.PointLayouter.PointGenerator;

public interface IPointGenerator
{
    public IEnumerable<Point> StartFrom(Point startPoint);
}
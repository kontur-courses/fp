using System.Drawing;
using FPTool;

namespace TagCloud.CloudLayouter.PointLayouter.PointGenerator;

public interface IPointGenerator
{
    public Result<IEnumerable<Point>> StartFrom(Point startPoint);
}
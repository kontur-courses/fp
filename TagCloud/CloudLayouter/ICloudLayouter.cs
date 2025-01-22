using System.Drawing;
using TagCloud.Models;

namespace TagCloud.CloudLayouter
{
    public interface ICloudLayouter
    {
        Result<RectangleF> GetPossibleNextRectangle(IEnumerable<RectangleF> cloudRectangles, SizeF rectangleSize);
    }
}

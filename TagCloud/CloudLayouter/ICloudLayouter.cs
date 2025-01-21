using System.Drawing;
using FPTool;

namespace TagCloud.CloudLayouter;

public interface ICloudLayouter
{
    public Result<Rectangle> PutNextRectangle(Size rectangleSize);
}
using System.Drawing;

namespace TagsCloudContainer.TagsCloudVisualization.CircularCloudLayouter;

public interface ICloudLayouter
{
    Result<Rectangle> PutNextRectangle(Size rectangleSize);
}
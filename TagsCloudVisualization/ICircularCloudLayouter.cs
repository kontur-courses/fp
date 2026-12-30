using System.Drawing;
using TagsCloudResult;

namespace TagsCloudVisualization;

public interface ICircularCloudLayouter
{
    Result<Rectangle> PutNextRectangle(Size rectangleSize);
    IReadOnlyList<Rectangle> Rectangles { get; }
}
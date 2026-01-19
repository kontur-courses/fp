using System.Drawing;

namespace TagCloudContainer;

public interface ICloudLayouter
{
    Result<Rectangle> PutNextRectangle(Size size);
}
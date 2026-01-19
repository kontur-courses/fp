using System.Drawing;
using TagsCloudContainer.Classes;

namespace TagsCloudContainer;

public interface ICloudLayouter
{
    Result<Rectangle> PutNextRectangle(Size size);
}
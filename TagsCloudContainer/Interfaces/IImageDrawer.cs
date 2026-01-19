using System.Collections;
using System.Drawing;
using TagsCloudContainer.Classes;

namespace TagsCloudContainer;

public interface IImageDrawer
{
    Result<None> GenerateImage(ImageDrawerOptions options);
}
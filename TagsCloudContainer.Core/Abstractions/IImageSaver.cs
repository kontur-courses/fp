using System.Drawing;
using TagsCloudResult;

namespace TagsCloudContainer.Core.Abstractions;

public interface IImageSaver
{
    Result Save(Bitmap bitmap, string path);
}
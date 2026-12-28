using System.Drawing;
using TagsCloudResult;

namespace TagsCloudContainer.Core.Abstractions;

public interface IImageSaver
{
    Result<bool> Save(Bitmap bitmap, string path);
}
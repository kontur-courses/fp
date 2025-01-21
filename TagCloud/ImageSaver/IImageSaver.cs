using System.Drawing;
using FPTool;

namespace TagCloud.ImageSaver;

public interface IImageSaver
{
    public Result<string> Save(Bitmap image);
}
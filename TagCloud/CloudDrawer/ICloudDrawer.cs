using System.Drawing;
using TagCloud.Models;

namespace TagCloud.CloudDrawer
{
    public interface ICloudDrawer
    {
        Result<Bitmap> DrawWords(IEnumerable<WordTag> words);
    }
}

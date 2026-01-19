using System.Drawing;

namespace TagCloudContainer;

public interface ICloudVisualizer
{
    public Result<string> Render(IEnumerable<Tag> tags, TagCloudSettings settings);
}
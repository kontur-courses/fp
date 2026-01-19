using System.Drawing;

namespace TagCloudContainer;

public interface ITextMeasurer
{
    Result<Size> Measure(string text, int fontSize);
}

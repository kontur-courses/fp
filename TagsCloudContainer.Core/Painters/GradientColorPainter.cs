using System.Drawing;
using TagsCloudContainer.Core.Abstractions;

namespace TagsCloudContainer.Core.Painters;

public class GradientColorPainter : IPainter
{
    public string Name => "Gradient";
    public Color GetColor(int frequency, int maxFrequency)
    {
        //Чем чаще слово, тем краснее. Чем реже - тем синее.
        var ratio = (double)frequency / maxFrequency;
        var red = (int)(255 * ratio);
        var blue = (int)(255 * (1 - ratio));
        return Color.FromArgb(red, 0, blue);
    }
}
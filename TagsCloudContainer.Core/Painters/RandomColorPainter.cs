using System.Drawing;
using TagsCloudContainer.Core.Abstractions;

namespace TagsCloudContainer.Core.Painters;

public class RandomColorPainter : IPainter
{
    public string Name => "Random";
    public Color GetColor(int frequency, int maxFrequency)
    {
        return Color.FromArgb(
            Random.Shared.Next(256),
            Random.Shared.Next(256),
            Random.Shared.Next(256));
    }
}
using System.Drawing;
using TagsCloudContainer.Core.Abstractions;

namespace TagsCloudContainer.Core.Painters;

public class SolidColorPainter : IPainter
{
    private readonly Color color;
    public string Name => "Solid";

    public SolidColorPainter(Color color)
    {
        this.color = color;
    }

    public Color GetColor(int frequency, int maxFrequency) => color;
}
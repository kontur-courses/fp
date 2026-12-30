using System.Drawing;

namespace TagsCloudContainer.Core.Abstractions;

public interface IPainter
{
    Color GetColor(int frequency, int maxFrequency);
    string Name { get; }
}
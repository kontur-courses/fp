using System.Drawing;

namespace TagCloudContainer;

public class GradientPaletteConfiguration
{
    public Color BaseColor { get; init; } = Color.Red;
    public float MinIntensity { get; init; } = 0.3f;
    public float MaxIntensity { get; init; } = 1.0f;
}
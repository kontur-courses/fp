using System.Drawing;

namespace TagCloudContainer;

public class GradientPalette : IPalette
{
    private readonly GradientPaletteConfiguration _config;
    private int _maxFrequency = 1;

    public GradientPalette(GradientPaletteConfiguration config)
    {
        _config = config;
    }

    public void SetMaxFrequency(int maxFrequency)
    {
        _maxFrequency = Math.Max(1, maxFrequency);
    }

    public Color GetColor(string word, int frequency)
    {
        var f = Math.Max(1, frequency);
        var max = Math.Max(1, _maxFrequency);

        var t = MathF.Log(f) / MathF.Log(max);

        t = 1f - t;

        var intensity =
            _config.MinIntensity +
            t * (_config.MaxIntensity - _config.MinIntensity);

        return Color.FromArgb(
            (int)(_config.BaseColor.R * intensity),
            (int)(_config.BaseColor.G * intensity),
            (int)(_config.BaseColor.B * intensity)
        );
    }
}
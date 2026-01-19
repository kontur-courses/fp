using System.Drawing;

namespace TagCloudContainer;

public class DefaultColorPalette : IPalette
{
    private readonly PaletteConfiguration _config;
    private readonly Random _random = new();

    public DefaultColorPalette(PaletteConfiguration config)
    {
        _config = config;
    }

    public Color GetColor(string word, int frequency)
    {
        return _config.AvailableColors[
            Math.Abs(word.GetHashCode()) % _config.AvailableColors.Length
        ];
    }
}
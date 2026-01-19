using System.Drawing;

namespace TagCloudContainer;

public class FrequencyBasedPalette : IPalette
{
    private readonly (int threshold, Color color)[] _rules;

    public FrequencyBasedPalette()
    {
        _rules = new[]
        {
            (1, Color.LightPink),
            (3, Color.HotPink),
            (5, Color.DeepPink),
            (10, Color.Red),
            (20, Color.DarkRed),
            (int.MaxValue, Color.Black)
        };
    }

    public Color GetColor(string word, int frequency)
    {
        return _rules.First(r => frequency <= r.threshold).color;
    }
}
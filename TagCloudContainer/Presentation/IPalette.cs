using System.Drawing;

namespace TagCloudContainer;

public interface IPalette
{
    Color GetColor(string word, int frequency);
}
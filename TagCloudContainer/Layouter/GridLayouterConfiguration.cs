using System.Drawing;

namespace TagCloudContainer;

public class GridLayouterConfiguration
{
    public int CellWidth { get; init; } = 50;
    public int CellHeight { get; init; } = 30;

    public int Padding { get; init; } = 10;
    public int Columns { get; init; } = 5;

    public Point Start { get; init; } = Point.Empty;
}
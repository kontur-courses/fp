using System.Drawing;

namespace TagCloudContainer;

public class GridCloudLayouter : ICloudLayouter
{
    private readonly GridLayouterConfiguration _config;
    private int _index;

    private int _currentCellWidth;
    private int _currentCellHeight;

    public GridCloudLayouter(GridLayouterConfiguration config)
    {
        _config = config;
        _index = 0;

        _currentCellWidth = _config.CellWidth;
        _currentCellHeight = _config.CellHeight;
    }

    public Result<Rectangle> PutNextRectangle(Size size)
    {
        if (size.Width <= 0 || size.Height <= 0)
            return Result<Rectangle>.Failure(
                "Размер слова некорректен."
            );

        _currentCellWidth = Math.Max(_currentCellWidth, size.Width + _config.Padding);
        _currentCellHeight = Math.Max(_currentCellHeight, size.Height + _config.Padding);

        var col = _index % _config.Columns;
        var row = _index / _config.Columns;

        var location = new Point(
            _config.Start.X + col * _currentCellWidth,
            _config.Start.Y + row * _currentCellHeight
        );

        _index++;

        return Result<Rectangle>.Success(new Rectangle(location, size));
    }
}
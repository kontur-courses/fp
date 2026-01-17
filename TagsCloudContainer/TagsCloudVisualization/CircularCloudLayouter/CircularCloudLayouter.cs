using System.Drawing;
using TagsCloudContainer.TagsCloudVisualization.PointGenerator;
using TagsCloudContainer.TagsCloudVisualization.Render;

namespace TagsCloudContainer.TagsCloudVisualization.CircularCloudLayouter;

public class CircularCloudLayouter : ICloudLayouter
{
    private readonly List<Rectangle> _rectangles = [];

    private readonly IPointGenerator _pointGenerator;

    private readonly int _maxPointsPerRectangle;

    private Rectangle _candidateRect;

    public CircularCloudLayouter(TagCloudSettings settings, IPointGenerator pointGenerator)
    {
        ArgumentNullException.ThrowIfNull(pointGenerator);
        ArgumentNullException.ThrowIfNull(settings);

        _maxPointsPerRectangle = settings.MaxPointsPerRectangle;
        _pointGenerator = pointGenerator;
    }


    public Result<Rectangle> PutNextRectangle(Size rectangleSize)
    {
        if (rectangleSize.Width <= 0 || rectangleSize.Height <= 0)
            return Result.Fail<Rectangle>("Rectangle size must be positive");

        var points = _pointGenerator.GetPoints().Take(_maxPointsPerRectangle);

        foreach (var point in points)
        {
            var candidateRect = new Rectangle(point, rectangleSize);

            if (_rectangles.Any(rect => rect.IntersectsWith(candidateRect)))
                continue;

            _rectangles.Add(candidateRect);
            return Result.Ok(candidateRect);
        }

        return Result.Fail<Rectangle>(
            $"Не удалось разместить прямоугольник {_rectangles.Count + 1} " +
            $"после поиска {_maxPointsPerRectangle} точек");
    }
}
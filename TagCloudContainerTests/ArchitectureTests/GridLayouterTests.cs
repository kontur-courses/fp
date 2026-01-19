using System.Drawing;
using FluentAssertions;
using TagCloudContainer;

namespace TagCloudContainerTests;

public class GridLayouterTests
{
    private static TagCloudGenerator CreateRealGenerator(TagCloudSettings settings)
    {
        var fileReader = new TxtFileReader();

        var processor = new WordProcessingPipeline(
            new LowercaseProcessor(),
            new BoringWordFilter(new[] { "and", "or", "the" })
        );

        var analyzer = new WordFrequencyAnalyzer();

        var layouter = new CircularCloudLayouterAdapter();

        var visualizer = new TagCloudRenderer();

        var palette = new GradientPalette(
            new GradientPaletteConfiguration
            {
                BaseColor = Color.Blue
            }
        );

        var fontSizeStrategy = new LinearFontSizeStrategy(
            min: 12,
            max: 48
        );

        var textMeasurer = new TextMeasurer();

        return new TagCloudGenerator(
            settings,
            fileReader,
            processor,
            analyzer,
            layouter,
            visualizer,
            palette,
            fontSizeStrategy,
            textMeasurer
        );
    }
    
    [Test]
    public void GridLayouter_ShouldPlaceSecondRectangleToTheRight()
    {
        var config = new GridLayouterConfiguration
        {
            CellWidth = 100,
            CellHeight = 50,
            Columns = 3,
            Start = Point.Empty
        };

        var layouter = new GridCloudLayouter(config);

        var first = layouter.PutNextRectangle(new Size(30, 20)).Value;
        var second = layouter.PutNextRectangle(new Size(30, 20)).Value;

        second.X.Should().BeGreaterThan(first.X);
        second.Y.Should().Be(first.Y);
    }
    
    [Test]
    public void GridLayouter_ShouldMoveToNextRow_AfterColumnLimit()
    {
        var config = new GridLayouterConfiguration
        {
            CellWidth = 100,
            CellHeight = 50,
            Columns = 2,
            Start = Point.Empty
        };

        var layouter = new GridCloudLayouter(config);

        layouter.PutNextRectangle(new Size(30, 20));
        layouter.PutNextRectangle(new Size(30, 20));
        var third = layouter.PutNextRectangle(new Size(30, 20)).Value;

        third.Y.Should().BeGreaterThan(0);
        third.X.Should().Be(0);
    }

    [Test]
    public void GridLayouter_ShouldNotOverlapRectangles()
    {
        var config = new GridLayouterConfiguration
        {
            CellWidth = 50,
            CellHeight = 30,
            Padding = 10,
            Columns = 3,
            Start = Point.Empty
        };

        var layouter = new GridCloudLayouter(config);

        var rects = new List<Rectangle>();

        for (int i = 0; i < 6; i++)
        {
            rects.Add(layouter.PutNextRectangle(new Size(40, 20)).Value);
        }

        foreach (var a in rects)
        foreach (var b in rects)
        {
            if (a == b) continue;
            a.IntersectsWith(b).Should().BeFalse();
        }
    }

}
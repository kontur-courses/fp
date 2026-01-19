using FluentAssertions;
using TagCloudContainer;
using NUnit.Framework;
using System.Drawing;

namespace TagCloudContainerTests;

public class GridCloudLayouterResultTests
{
    private GridCloudLayouter CreateLayouter()
        => new(new GridLayouterConfiguration
        {
            CellWidth = 50,
            CellHeight = 30,
            Columns = 2
        });

    [Test]
    public void PutNextRectangle_ShouldFail_OnInvalidSize()
    {
        var layouter = CreateLayouter();

        var result = layouter.PutNextRectangle(Size.Empty);

        result.IsSuccess.Should().BeFalse();
    }

    [Test]
    public void PutNextRectangle_ShouldPlaceRectangles_InGrid()
    {
        var layouter = CreateLayouter();

        var r1 = layouter.PutNextRectangle(new Size(20, 10));
        var r2 = layouter.PutNextRectangle(new Size(20, 10));

        r1.IsSuccess.Should().BeTrue();
        r2.IsSuccess.Should().BeTrue();
        r2.Value!.X.Should().BeGreaterThan(r1.Value!.X);
    }
}
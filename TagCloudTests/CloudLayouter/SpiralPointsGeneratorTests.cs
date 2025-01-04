using FluentAssertions;
using FluentAssertions.Execution;
using SkiaSharp;
using TagCloud.PointsGenerator;
using TagCloud.Utility;

namespace TagCloudTests.CloudLayouter;

[TestFixture]
[TestOf(typeof(SpiralPointsGenerator))]
public class SpiralPointsGeneratorTests
{
    [TestCase(-1, 10, TestName = "radius is negative")]
    [TestCase(0, 3, TestName = "radius is zero")]
    [TestCase(5, -11, TestName = "angleOffset is negative")]
    [TestCase(100, 0, TestName = "angleOffset is zero")]
    public void SpiralPointsGenerator_ShouldReturnResult_WithInvalidParams(double radius,
        double angleOffset)
    {
        var start = new SKPoint(0, 0);

        var result = SpiralPointsGenerator.Create(start, radius, angleOffset);

        using var _ = new AssertionScope();
        result.Should().BeOfType<Result<SpiralPointsGenerator>>();
        result.Error.Should().NotBeNull();
    }

    [Test]
    public void SpiralPointsGenerator_ShouldReturnExactListOfFiveFirstPoints_WithSpecialParams()
    {
        var spiralPointsGenerator = SpiralPointsGenerator
            .Create(new SKPoint(0, 0), 2, 360)
            .GetValueOrThrow();
        var expectedListOfPoints = new List<SKPoint>
        { 
            new(0, 0), new(2, 0), new(4, 0), new(6, 0), new(8, 0)
        };
        
        var actualListOfPoints = Enumerable
            .Range(0, 5)
            .Select(_ => spiralPointsGenerator.GetNextPoint())
            .ToList();
        
        actualListOfPoints.Should().BeEquivalentTo(expectedListOfPoints);
    }
}
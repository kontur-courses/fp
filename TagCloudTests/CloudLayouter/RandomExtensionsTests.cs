using FluentAssertions;
using FluentAssertions.Execution;
using SkiaSharp;
using TagCloud.Utility;

namespace TagCloudTests.CloudLayouter;

[TestFixture]
[TestOf(typeof(RandomExtensions))]
public class RandomExtensionsTests
{
    private const int Seed = 123456789;
    private readonly Random random = new(Seed);
    
    [TestCase(0, 5, TestName = "MinValue is zero")] 
    [TestCase(-1, 10, TestName = "MinValue is negative")]
    [TestCase(50, 20, TestName = "MinValue is greater than MaxValue")]
    public void NextSkSize_ShouldReturnResult_WithInvalidParams(int minValue, int maxValue)
    {
        var result = random.NextSkSize(minValue, maxValue);

        using var _ = new AssertionScope();
        result.Should().BeOfType<Result<SKSize>>();
        result.Error.Should().NotBeNull();
    }

    [Test]
    public void NextSkSize_ShouldReturnExpectedNextSkSize()
    {
        var seed = random.Next();
        var testRandom = new Random(seed);
        var expectedRandom = new Random(seed);

        var actualSize = testRandom.NextSkSize(1, int.MaxValue).GetValueOrThrow();
        var expectedSize = new SKSize(
            expectedRandom.Next(1, int.MaxValue),
            expectedRandom.Next(1, int.MaxValue));
        
        actualSize.Should().BeEquivalentTo(expectedSize);
    }

    [Test]
    public void NextSkPoint_ShouldReturnExpectedNextSkPoint()
    {
        var seed = random.Next();
        var pointRandomizer = new Random(seed);
        var expectedRandomizer = new Random(seed);
        
        var actualPoint = pointRandomizer.NextSkPoint(int.MinValue, int.MaxValue);
        var expectedPoint = new SKPoint(
            expectedRandomizer.Next(int.MinValue, int.MaxValue),
            expectedRandomizer.Next(int.MinValue, int.MaxValue));
        
        actualPoint.Should().BeEquivalentTo(expectedPoint);
    }
}
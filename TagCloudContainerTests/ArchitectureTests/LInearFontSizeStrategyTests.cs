using FluentAssertions;
using NUnit.Framework;
using TagCloudContainer;

namespace TagCloudContainerTests;

public class LinearFontSizeStrategyTests
{
    [Test]
    public void FontSize_ShouldIncrease_WhenFrequencyIncreases()
    {
        var strategy = new LinearFontSizeStrategy(min: 10, max: 50);

        var small = strategy.GetFontSize(1);
        var medium = strategy.GetFontSize(3);
        var large = strategy.GetFontSize(6);

        small.Should().BeLessThan(medium);
        medium.Should().BeLessThan(large);
    }

    [Test]
    public void FontSize_ShouldNotBeLessThanMinimum()
    {
        var strategy = new LinearFontSizeStrategy(min: 12, max: 40);

        var size = strategy.GetFontSize(0);

        size.Should().Be(12);
    }

    [Test]
    public void FontSize_ShouldNotExceedMaximum()
    {
        var strategy = new LinearFontSizeStrategy(min: 12, max: 40);

        var size = strategy.GetFontSize(100);

        size.Should().Be(40);
    }
}
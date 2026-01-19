using FluentAssertions;
using TagCloudContainer;
using NUnit.Framework;

namespace TagCloudContainerTests;

public class TextMeasurerResultTests
{
    private readonly TextMeasurer _measurer = new();

    [Test]
    public void Measure_ShouldFail_OnEmptyText()
    {
        var result = _measurer.Measure("", 12);

        result.IsSuccess.Should().BeFalse();
    }

    [Test]
    public void Measure_ShouldFail_OnInvalidFontSize()
    {
        var result = _measurer.Measure("text", -1);

        result.IsSuccess.Should().BeFalse();
    }

    [Test]
    public void Measure_ShouldReturnSize_ForValidInput()
    {
        var result = _measurer.Measure("hello", 12);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Width.Should().BeGreaterThan(0);
        result.Value!.Height.Should().BeGreaterThan(0);
    }
}
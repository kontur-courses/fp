using FluentAssertions;
using TagCloudContainer;

namespace TagCloudContainerTests;

public class TextMeasurerTests
{
    [Test]
    public void TextMeasurer_ShouldReturnLargerSize_ForLargerFont()
    {
        var measurer = new TextMeasurer();

        var small = measurer.Measure("test", 10).Value;
        var large = measurer.Measure("test", 20).Value;

        large.Width.Should().BeGreaterThan(small.Width);
        large.Height.Should().BeGreaterThan(small.Height);
    }
    
    [Test]
    public void TextMeasurer_ShouldReturnWiderSize_ForLongerText()
    {
        var measurer = new TextMeasurer();

        var shortWord = measurer.Measure("a", 20).Value;
        var longWord = measurer.Measure("longword", 20).Value;

        longWord.Width.Should().BeGreaterThan(shortWord.Width);
    }
}
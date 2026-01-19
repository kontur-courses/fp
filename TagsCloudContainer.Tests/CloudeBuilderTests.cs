using System.Drawing;
using FluentAssertions;

namespace TagsCloudContainer.Tests;

public class CloudeBuilderTests
{
    [Test]
    public void BuildCloud_WhenWordLargerThanTargetSize_ShouldThrowException()
    {
        var fontMeasurer = new FontMeasurer(); 
        var builder = new SpiralCloudBuilder(fontMeasurer);
        
        var targetSize = new Size(10, 10); 
        var spiralParams = new SpiralParameters(5, 0);
        var words = new[] { "оченьдлинноесловооченьдлинноесловооченьдлинноесловооченьдлинноеслово" };
        
        var result = builder.BuildCloud(words, targetSize, spiralParams);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("exceeds the image area size");
    }
    
    [Test]
    public void BuildCloud_WithSmallWords_ShouldWorkCorrectly()
    {
        var fontMeasurer = new FontMeasurer();
        var builder = new SpiralCloudBuilder(fontMeasurer);
        var targetSize = new Size(500, 500);
        var spiralParams = new SpiralParameters(5, 0);
        var words = new[] { "мама", "мыла", "раму", "привет", "мир" };
        
        var result = builder.BuildCloud(words, targetSize, spiralParams);
        var resultValue = result.GetValueOrThrow().ToList();

        resultValue.Should().HaveCount(5);
        foreach (var wordRect in resultValue)
        {
            wordRect.Word.Should().NotBeNullOrEmpty();
            wordRect.FontSize.Should().BeGreaterThan(0);
            wordRect.Rectangle.Width.Should().BeGreaterThan(0);
            wordRect.Rectangle.Height.Should().BeGreaterThan(0);
        }
    }

    [Test]
    public void BuildCloud_ShouldSortWordsByFrequency()
    {
        var fontMeasurer = new FontMeasurer();
        var builder = new SpiralCloudBuilder(fontMeasurer);
        var targetSize = new Size(500, 500);
        var spiralParams = new SpiralParameters(5, 0);
        var words = new[] { "раз", "два", "раз", "три", "раз", "два", "раз" };
        
        var result = builder.BuildCloud(words, targetSize, spiralParams);
        var resultValue = result.GetValueOrThrow().ToList();
        
        resultValue.Should().HaveCount(3); 
        resultValue[0].Word.Should().Be("раз"); 
        resultValue[1].Word.Should().Be("два"); 
        resultValue[2].Word.Should().Be("три"); 
        resultValue[0].FontSize.Should().BeGreaterThan(resultValue[1].FontSize);
        resultValue[1].FontSize.Should().BeGreaterThan(resultValue[2].FontSize);
    }

    [Test]
    public void BuildCloud_WithEmptyWords_ShouldReturnError()
    {
        var fontMeasurer = new FontMeasurer();
        var builder = new SpiralCloudBuilder(fontMeasurer);
        var targetSize = new Size(500, 500);
        var spiralParams = new SpiralParameters(5, 0);
        var words = Array.Empty<string>();
        
        var result = builder.BuildCloud(words, targetSize, spiralParams);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("No valid words to create cloud");
    }
    
}
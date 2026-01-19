using FluentAssertions;
using System.Drawing;
using TagCloudContainer;

namespace TagCloudContainerTests;

public class ColorPaletteTests
{
    [Test]
    public void GetColor_ShouldReturnSameColor_ForSameWord()
    {
        var palette = CreatePalette();

        var firstCall = palette.GetColor("apple", 1);
        var secondCall = palette.GetColor("apple", 10);

        firstCall.Should().Be(secondCall);
    }

    private static DefaultColorPalette CreatePalette()
    {
        return new DefaultColorPalette(
            new PaletteConfiguration
            {
                AvailableColors = new[]
                {
                    Color.Red,
                    Color.Blue,
                    Color.Green
                }
            });
    }
    
    [Test]
    public void GetColor_ShouldDistributeColors_BetweenDifferentWords()
    {
        var palette = CreatePalette();

        var color1 = palette.GetColor("apple", 1);
        var color2 = palette.GetColor("banana", 1);

        var availableColors = new[]
        {
            Color.Red,
            Color.Blue,
            Color.Green
        };

        availableColors.Should().Contain(color1);
        availableColors.Should().Contain(color2);
    }
    
    [Test]
    public void GetColor_ShouldReturnColor_FromAvailableColors()
    {
        var colors = new[] { Color.Red, Color.Blue };
        var palette = new DefaultColorPalette(
            new PaletteConfiguration { AvailableColors = colors }
        );

        var color = palette.GetColor("apple", 1);

        colors.Should().Contain(color);
    }
    
    [Test]
    public void FrequencyBasedPalette_ShouldAlwaysReturnColor()
    {
        var palette = new FrequencyBasedPalette();

        var color = palette.GetColor("word", 100);

        color.Should().NotBe(default(Color));
    }
    
    [Test]
    public void FrequencyBasedPalette_ShouldReturnDifferentColors_ForDifferentFrequencies()
    {
        var palette = new FrequencyBasedPalette();

        var low = palette.GetColor("apple", 1);
        var high = palette.GetColor("apple", 10);

        low.Should().NotBe(high);
    }
    
    [Test]
    public void GradientPalette_MostFrequentWord_ShouldBeDarkest()
    {
        var palette = new GradientPalette(
            new GradientPaletteConfiguration
            {
                BaseColor = Color.Blue
            });

        palette.SetMaxFrequency(100);

        var rare = palette.GetColor("rare", 1);
        var common = palette.GetColor("common", 100);

        common.B.Should().BeLessThan(rare.B);
    }
    
    [Test]
    public void GradientPalette_ShouldProduceDifferentShades_ForCloseFrequencies()
    {
        var palette = new GradientPalette(
            new GradientPaletteConfiguration
            {
                BaseColor = Color.Red
            });

        palette.SetMaxFrequency(100);

        var f10 = palette.GetColor("a", 10);
        var f20 = palette.GetColor("b", 20);

        f10.R.Should().NotBe(f20.R);
    }
    
    [Test]
    public void GradientPalette_ShouldNotExceedBaseColor()
    {
        var baseColor = Color.Green;

        var palette = new GradientPalette(
            new GradientPaletteConfiguration
            {
                BaseColor = baseColor
            });

        palette.SetMaxFrequency(10);

        var color = palette.GetColor("x", 1);

        color.R.Should().BeLessThanOrEqualTo(baseColor.R);
        color.G.Should().BeLessThanOrEqualTo(baseColor.G);
        color.B.Should().BeLessThanOrEqualTo(baseColor.B);
    }
}
using FluentAssertions;
using TagCloudContainer;
using NUnit.Framework;
using System.Drawing;

namespace TagCloudContainerTests;

public class TagCloudRendererResultTests
{
    [Test]
    public void Render_ShouldFail_OnNullTags()
    {
        var renderer = new TagCloudRenderer();

        var result = renderer.Render(null!, new TagCloudSettings());

        result.IsSuccess.Should().BeFalse();
    }

    [Test]
    public void Render_ShouldCreateFile_OnValidInput()
    {
        var path = Path.GetTempFileName() + ".png";

        var renderer = new TagCloudRenderer();
        var tags = new[]
        {
            new Tag("test", 12, new Rectangle(0,0,50,20), Color.Black)
        };

        var settings = new TagCloudSettings
        {
            OutputFilePath = path,
            ImageWidth = 100,
            ImageHeight = 100
        };

        var result = renderer.Render(tags, settings);

        result.IsSuccess.Should().BeTrue();
        File.Exists(path).Should().BeTrue();
    }
}
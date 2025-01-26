using TagCloud;
using TagCloudApplication;

namespace TagCloudTests;

public class TagCloudGeneratorTests
{
    private Options options = new()
    {
        DestinationPath = @"..\..\..\Results",
        SourcePath = @"..\..\..\Results\text.txt",
        MyStemExePath = "mystem.exe",
        Name = "default.png",
        ColorScheme = "random",
        Font = "Arial",
        FontSize = 20,
        UnusedPartsOfSpeech = new[] { "PR", "PART", "CONJ", "INTJ" },
        Density = 0.1,
        Width = 100,
        Height = 100,
    };

    [Test]
    public void ShouldGenerateTagCloud_WithCorrectConfiguration()
    {
        var action = () =>
            options.AsResult().Then(TagCloudServicesFactory.ConfigureServiceAndGet<TagCloudGenerator>)
                .Then(generator => generator.Generate())
                .GetValueOrThrow();
        action.Should().NotThrow();
    }
}
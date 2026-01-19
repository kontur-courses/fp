using FakeItEasy;
using FluentAssertions;
using TagCloudContainer;
using NUnit.Framework;

namespace TagCloudContainerTests;

public class TagCloudGeneratorResultTests
{
    [Test]
    public void Generate_ShouldFail_WhenFileReaderFails()
    {
        var fileReader = A.Fake<IFileReader>();
        A.CallTo(() => fileReader.ReadAllWords(A<string>._))
            .Returns(Result<IEnumerable<string>>.Failure("file error"));

        var generator = Create(fileReader);

        var result = generator.Generate();

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("file error");
    }
    
    public static TagCloudGenerator Create(IFileReader reader)
    {
        return new TagCloudGenerator(
            new TagCloudSettings(),
            reader,
            A.Fake<IWordProcessor>(),
            A.Fake<IWordFrequencyAnalyzer>(),
            A.Fake<ICloudLayouter>(),
            A.Fake<ICloudVisualizer>(),
            A.Fake<IPalette>(),
            A.Fake<IFontSizeStrategy>(),
            A.Fake<ITextMeasurer>()
        );
    }
}
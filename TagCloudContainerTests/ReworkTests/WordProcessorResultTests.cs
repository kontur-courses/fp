using FluentAssertions;
using TagCloudContainer;
using NUnit.Framework;

namespace TagCloudContainerTests;

public class WordProcessorResultTests
{
    [Test]
    public void LowercaseProcessor_ShouldFail_OnNull()
    {
        var processor = new LowercaseProcessor();

        var result = processor.Process(null!);

        result.IsSuccess.Should().BeFalse();
    }

    [Test]
    public void BoringWordFilter_ShouldRemoveBoringWords()
    {
        var filter = new BoringWordFilter(new[] { "and", "the" });

        var result = filter.Process(new[] { "The", "code", "and", "design" });

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo("code", "design");
    }

    [Test]
    public void Pipeline_ShouldStop_OnProcessorFailure()
    {
        var broken = new FakeFailingProcessor();
        var pipeline = new WordProcessingPipeline(broken);

        var result = pipeline.Process(new[] { "word" });

        result.IsSuccess.Should().BeFalse();
    }

    private class FakeFailingProcessor : IWordProcessor
    {
        public Result<IEnumerable<string>> Process(IEnumerable<string> words)
            => Result<IEnumerable<string>>.Failure("fail");
    }
}
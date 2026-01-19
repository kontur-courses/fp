using FluentAssertions;
using TagCloudContainer;
using NUnit.Framework;

namespace TagCloudContainerTests;

public class ResultTests
{
    [Test]
    public void Success_ShouldContainValue_AndNoError()
    {
        var result = Result<int>.Success(42);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
        result.Error.Should().BeNull();
    }

    [Test]
    public void Failure_ShouldContainError_AndNoValue()
    {
        var result = Result<int>.Failure("error");

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().Be(0);
        result.Error.Should().Be("error");
    }
}

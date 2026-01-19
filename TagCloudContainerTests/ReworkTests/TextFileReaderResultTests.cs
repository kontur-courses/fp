using FluentAssertions;
using TagCloudContainer;
using NUnit.Framework;

namespace TagCloudContainerTests;

public class TextFileReaderResultTests
{
    [Test]
    public void ReadAllWords_ShouldFail_WhenFileDoesNotExist()
    {
        var reader = new TxtFileReader();

        var result = reader.ReadAllWords("missing_file.txt");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("не найден");
    }

    [Test]
    public void ReadAllWords_ShouldReturnWords_WhenFileExists()
    {
        var path = Path.GetTempFileName();
        File.WriteAllLines(path, new[] { "one", "two", "", "three" });

        var reader = new TxtFileReader();
        var result = reader.ReadAllWords(path);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo("one", "two", "three");
    }
}
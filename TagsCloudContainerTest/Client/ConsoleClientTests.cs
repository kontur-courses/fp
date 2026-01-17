using System.Drawing;
using FakeItEasy;
using FluentAssertions;
using TagsCloudContainer.Client;


namespace TagsCloudContainerTest.Client;

[TestFixture]
public class ConsoleClientTests
{
    private ITagCloudService fakeService;
    private ConsoleClient client;

    [SetUp]
    public void SetUp()
    {
        fakeService = A.Fake<ITagCloudService>();
        client = new ConsoleClient(fakeService);
    }

    [TearDown]
    public void TearDown()
    {
        var tempFile = Path.GetTempFileName();
        if (File.Exists(tempFile))
            File.Delete(tempFile);
    }

    [Test]
    public void Run_ShouldReturnFailure_WhenInvalidArguments()
    {
        string[] invalidArgs = { "--invalid" };

        var result = client.Run(invalidArgs);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(1);
    }

    [Test]
    public void RunGenerate_ShouldReturnFailure_WhenInvalidTagCount()
    {
        var options = new GenerateOptions
        {
            TagCount = 0,
            InputFilePath = "test.txt",
            OutputFilePath = "out.png",
            MinFontSize = 10,
            MaxFontSize = 50,
            MinWordLength = 2
        };

        var result = client.RunGenerate(options);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(1);
    }

    [Test]
    public void RunGenerate_ShouldReturnFailure_WhenNonExistentFile()
    {
        var options = new GenerateOptions
        {
            TagCount = 10,
            InputFilePath = "nonexistent.txt",
            OutputFilePath = "out.png",
            MinFontSize = 10,
            MaxFontSize = 50,
            MinWordLength = 2
        };

        var result = client.RunGenerate(options);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(1);
    }

    [Test]
    public void CreateValidatedSettings_ShouldReturnError_WhenInvalidTagCount()
    {
        var options = new GenerateOptions { TagCount = 0 };
        var inputFile = "anyfile.txt";

        var result = ConsoleClient.CreateValidatedSettings(options, inputFile);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("TagsCount должен быть больше 0");
    }

    [Test]
    public void CreateValidatedSettings_ShouldReturnError_WhenInvalidMaxFontSize()
    {
        var options = new GenerateOptions
        {
            TagCount = 10,
            MinFontSize = 20,
            MaxFontSize = 10,
            MinWordLength = 2
        };
        var inputFile = "existing.txt";

        var result = ConsoleClient.CreateValidatedSettings(options, inputFile);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("MaxFontSize (10) должен быть больше MinFontSize (20)");
    }

    [Test]
    public void CreateValidatedSettings_ShouldReturnError_WhenNonExistentFile()
    {
        var options = new GenerateOptions
        {
            TagCount = 10,
            MinFontSize = 10,
            MaxFontSize = 50,
            MinWordLength = 2
        };
        var inputFile = @"C:\nonexistent\file.txt";

        var result = ConsoleClient.CreateValidatedSettings(options, inputFile);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Файл не найден");
    }

    [Test]
    public void CreateValidatedSettings_ShouldReturnSuccess_WhenValidOptions()
    {
        var options = new GenerateOptions
        {
            TagCount = 10,
            MinFontSize = 10,
            MaxFontSize = 50,
            MinWordLength = 2,
            FontName = "Arial",
            FontStyle = "Bold"
        };
        var inputFile = Path.GetTempFileName();
        File.WriteAllText(inputFile, "test");

        var result = ConsoleClient.CreateValidatedSettings(options, inputFile);

        result.IsSuccess.Should().BeTrue();
        result.Value.TagsCount.Should().Be(10);
        result.Value.MinFontSize.Should().Be(10);
        result.Value.MaxFontSize.Should().Be(50);
        result.Value.MinWordLength.Should().Be(2);
        result.Value.FontName.Should().Be("Arial");
        result.Value.FontStyle.Should().Be(FontStyle.Bold);
    }
    
    [Test]
    public void CreateValidatedSettings_ShouldReturnError_WhenInvalidFontStyleName()
    {
        var options = new GenerateOptions
        {
            TagCount = 10,
            MinFontSize = 10,
            MaxFontSize = 50,
            MinWordLength = 2,
            FontName = "Arial",
            FontStyle = "InvalidFontStyleName"
        };
        var inputFile = Path.GetTempFileName();
        File.WriteAllText(inputFile, "test");

        var result = ConsoleClient.CreateValidatedSettings(options, inputFile);

        result.IsSuccess.Should().BeFalse();
    }
}
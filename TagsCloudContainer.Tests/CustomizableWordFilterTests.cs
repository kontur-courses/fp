using TagsCloudContainer.Classes;

namespace TagsCloudContainer.Tests;

using FluentAssertions;
using NUnit.Framework;


[TestFixture]
public class CustomizableWordFilterTests
{
    private string _tempFilePath;
    
    [SetUp]
    public void SetUp() => _tempFilePath = Path.GetTempFileName();
    
    [TearDown]
    public void TearDown()
    {
        if (File.Exists(_tempFilePath))
            File.Delete(_tempFilePath);
    }
    
    [Test]
    public void Constructor_WithValidFile_ShouldLoadAndFilterWords()
    {
        File.WriteAllLines(_tempFilePath, new[] { "bad", "worse" });
        var filter = new CustomizableWordFilter();
        
        var result = filter.Filter(new[] { "good", "bad", "worse", "best" }, _tempFilePath);
        
        result.IsSuccess.Should().BeTrue();
        result.GetValueOrThrow().Should().BeEquivalentTo("good", "best");
    }
    
    [Test]
    public void Constructor_WhenFileNotFound_ShouldThrowFileNotFoundException()
    {
        var missingFile = "notfound.txt";
        var filter = new CustomizableWordFilter();
        
        var result = filter.Filter(new[] { "any", "word" }, missingFile);
        
        result.Error.Should().Contain("not found");
    }
    
    [Test]
    public void Constructor_WithEmptyOrNullPath_ShouldCreateEmptyFilter()
    {
        var filter = new CustomizableWordFilter();
        var words = new[] { "any", "word" };
        
        var result = filter.Filter(words, "");
        
        result.IsSuccess.Should().BeTrue();
        result.GetValueOrThrow().Should().BeEquivalentTo(words);
    }
    
    [Test]
    public void Constructor_ShouldIgnoreWhitespaceAndBeCaseInsensitive()
    {
        File.WriteAllLines(_tempFilePath, new[] 
        {
            "",
            "  WORLD  ",
            "Hello",
            " ",
            "\tHELP\t"
        });
        var filter = new CustomizableWordFilter();
        
        var result = filter.Filter(new[] { "world", "HELLO", "Hello", "good" }, _tempFilePath);
        
        result.IsSuccess.Should().BeTrue();
        result.GetValueOrThrow().Should().ContainSingle().Which.Should().Be("good");
    }
    
    [Test]
    public void Constructor_WhenDirectoryNotFound_ShouldError()
    {
        var missingDir = "missingDir";
        var fileInMissingDir = Path.Combine(missingDir, "words.txt");
        var filter = new CustomizableWordFilter();
        
        var result = filter.Filter(new[] { "any", "word" }, fileInMissingDir);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("File not found");
    }
}
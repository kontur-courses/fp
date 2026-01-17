using FluentAssertions;
using TagsCloudContainer.Lemmatization;

namespace TagsCloudContainerTest;

public class LemmatizationTest
{
    private WordProcessor wordProcessor;
    private List<string> words;

    [SetUp]
    public void Setup()
    {
        wordProcessor = new WordProcessor(new MyStemAnalyzer());
        words = ["красивые", "маме", "в", "под", "рамой", "мыла", "и", "он"];
    }

    [Test]
    public void ProcessWords_ShouldReturnLemmasInBaseForm_WhenGivenMixedInput()
    {
        var result = wordProcessor.Get(words);
        
        result.IsSuccess.Should().BeTrue("Lemmatization should succeed");
        
        result.Value.Should().Contain("красивый", "мама", "рама")
            .And.NotContain("красивые", "маме", "рамой");
    }

    [Test]
    public void ProcessWords_ShouldExcludeSpecificWords_WhenConfigured()
    {
        var processor = new WordProcessor(new MyStemAnalyzer())
            .AddWordFilter(word => word.Lemma.StartsWith("м"));

        var result = processor.Get(words);
        
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Contain("мама", "мыло")
            .And.NotContain("рама", "красивый");
    }
    
    [Test]
    public void ProcessWords_ShouldFilterByPartsOfSpeech_WhenConfigured()
    {
        var processor = new WordProcessor(new MyStemAnalyzer())
            .SetAllowedPartsOfSpeech(["S"])
            .ExcludeWords(["рама"]);

        var result = processor.Get(words);
        
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Contain("мама")
            .And.NotContain("рама", "красивый");
    }
}
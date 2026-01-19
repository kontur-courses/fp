using FluentAssertions;
using TagCloudContainer;

namespace TagCloudContainerTests;

public class WordProcessingTests
    {
        private static readonly string[] TestWords = ["Apple", "banana", "APPLE", "orange", "if", "for", "IF"];

        [Test]
        public void LowercaseProcessor_ShouldConvertAllWordsToLowerCase()
        {
            var processor = new LowercaseProcessor();
            var result = processor.Process(TestWords).Value.ToList();

            result.Should().BeEquivalentTo("apple", "banana", "apple", "orange", "if", "for", "if");
        }

        [Test]
        public void BoringWordFilter_ShouldExcludeSpecifiedWordsCaseInsensitive()
        {
            var boringWords = new[] { "if", "for", "orange" };
            var filter = new BoringWordFilter(boringWords);
            
            var wordsToFilter = new[] { "If", "FOR", "keep", "Orange", "KEEP" };
            
            var result = filter.Process(wordsToFilter).Value.ToList();
            
            result.Should().HaveCount(2);
            result.Should().ContainInOrder("keep", "KEEP");
        }
        
        [Test]
        public void WordProcessingPipeline_ShouldExecuteProcessorsInOrder()
        {
            var boringWords = new[] { "if" };
            var processors = new IWordProcessor[]
            {
                new LowercaseProcessor(),
                new BoringWordFilter(boringWords)
            };
            
            var pipeline = new WordProcessingPipeline(processors);
            
            var words = new[] { "Apple", "IF", "apple", "banana" };
            var result = pipeline.Process(words).Value.ToList();
            
            result.Should().HaveCount(3);
            result.Should().BeEquivalentTo("apple", "apple", "banana");
        }

        [Test]
        public void WordFrequencyAnalyzer_ShouldCountWordOccurrencesCorrectly()
        {
            var words = new[] { "apple", "banana", "apple", "orange", "banana", "apple" };
            var analyzer = new WordFrequencyAnalyzer();
            
            var frequencies = analyzer.GetFrequencies(words).Value;

            frequencies.Should().HaveCount(3);
            frequencies["apple"].Should().Be(3);
            frequencies["banana"].Should().Be(2);
            frequencies["orange"].Should().Be(1);
        }
    }
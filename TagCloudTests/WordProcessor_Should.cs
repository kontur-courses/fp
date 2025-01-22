using FluentAssertions;
using TagCloud.Config;
using TagCloud.Models;
using TagCloud.WordsProcessor;

namespace TagCloudTests
{
    [TestFixture]
    public class WordProcessor_Should
    {
        private WordProcessor wordProcessor;
        private AppConfig appConfig;

        [SetUp]
        public void SetUp()
        {
            appConfig = new AppConfig();

            wordProcessor = new WordProcessor(appConfig);
        }

        [Test]
        public void GetProcessedData_WhenFileWithBoringWordsIsEmpty()
        {
            var wordsData = new List<string>()
            {
                "€блоко",
                "банан",
                "груша",
            };

            var boringData = new List<string>();

            var result = wordProcessor.GetProcessedData(wordsData, boringData);

            result.IsSuccess.Should().BeTrue();

            result.Value.Should().HaveCount(wordsData.Count);
        }

        [Test]
        public void GetProcessedData_WhenFileWithBoringWordsIsNotEmpty()
        {
            var wordsData = new List<string>()
            {
                "€блоко",
                "банан",
                "груша",
            };

            var boringData = new List<string>()
            {
                "€блоко",
                "арбуз",
            };

            var result = wordProcessor.GetProcessedData(wordsData, boringData);

            result.IsSuccess.Should().BeTrue();

            result.Value.Should().NotContain(word => boringData.Contains(word.Content));
        }

        [Test]
        public void GetProcessedData_CorrectCalculateWordSize()
        {
            var wordsData = new List<string>()
            {
                "€блоко",
                "банан",
                "груша",
                "€блоко",
                "банан",
                "€блоко",
                "€блоко",
                "€блоко",
                "€блоко",
                "€блоко",
                "€блоко",
            };

            var boringData = new List<string>();

            var fontSize = appConfig.FontConfig.FontSize;

            var expectedData = new List<Word>()
            {
                new( "груша", fontSize + (int)Math.Ceiling(Math.Log2(wordsData.Count(x => x == "груша")))),
                new( "банан", fontSize + (int)Math.Ceiling(Math.Log2(wordsData.Count(x => x == "банан")))),
                new( "€блоко", fontSize + (int)Math.Ceiling(Math.Log2(wordsData.Count(x => x == "€блоко")))),
            };

            var result = wordProcessor.GetProcessedData(wordsData, boringData);

            result.IsSuccess.Should().BeTrue();

            result.Value.Should().BeEquivalentTo(expectedData);
        }

        [Test]
        public void GetProcessedData_InDescendingOrder()
        {
            var wordsData = new List<string>()
            {
                "€блоко",
                "банан",
                "груша",
                "€блоко",
                "банан",
                "€блоко",
                "€блоко",
                "€блоко",
            };

            var boringData = new List<string>();

            var fontSize = appConfig.FontConfig.FontSize;

            var result = wordProcessor.GetProcessedData(wordsData, boringData);

            result.IsSuccess.Should().BeTrue();

            result.Value.Should().BeInDescendingOrder(word => word.FontSize);
        }

        [Test]
        public void ReturnEmptyProcessedData_WhenSourceWordFileIsEmpty()
        {
            var wordsData = new List<string>();

            var boringData = new List<string>();

            var result = wordProcessor.GetProcessedData(wordsData, boringData);

            result.IsSuccess.Should().BeTrue();

            result.Value.Should().BeEmpty();
        }
    }
}
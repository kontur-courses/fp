using TagCloud.Config;
using TagCloud.Models;

namespace TagCloud.WordsProcessor
{
    public class WordProcessor : IWordProcessor
    {
        private readonly AppConfig appConfig;

        public WordProcessor(AppConfig appConfig)
        {
            this.appConfig = appConfig;
        }

        public Result<IEnumerable<Word>> GetProcessedData(IEnumerable<string> wordsData, IEnumerable<string> boringWords)
        {
            try
            {
                var wordsCounts = new Dictionary<string, int>();

                var succesWords = wordsData.Where(word => !boringWords.Contains(word));

                foreach (var word in succesWords)
                {
                    if (!wordsCounts.ContainsKey(word))
                        wordsCounts[word] = 0;

                    wordsCounts[word]++;
                }

                return ConvertToWords(wordsCounts);
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<Word>>($"Не удалось обработать слова: {ex.Message}");
            }
        }

        private Result<IEnumerable<Word>> ConvertToWords(Dictionary<string, int> wordsCounts)
        {
            try
            {
                var sortedWords = wordsCounts.OrderBy(wordCountPair => wordCountPair.Value);

                var stack = new Stack<Word>();

                foreach (var (word, count) in sortedWords)
                {
                    var fontSize = appConfig.FontConfig.FontSize + (int)Math.Round(Math.Log2(count));

                    stack.Push(new Word(word, fontSize));
                }

                return stack;
            }
            catch (Exception ex)
            {
                return Result.Fail<IEnumerable<Word>>($"Не удалось конвертировать слова: {ex.Message}");
            }
        }
    }
}

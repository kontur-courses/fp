using WordsCloudGenerator.Words.WordsInterfaces;

namespace WordsCloudGenerator.Words;

public class StopWordsFilter : IStopWordsFilter
{
    private readonly HashSet<string> _stopWords;
    public static readonly string[] DefaultEnglishStopWords = [
        "a", "an", "the", "and", "or", "but", "in", "on", "at", "to",
        "for", "of", "with", "by", "as", "is", "are", "was", "were",
        "be", "been", "am", "i", "you", "he", "she", "it", "we", "they",
        "my", "your", "his", "her", "its", "our", "their", "me", "him",
        "us", "them", "this", "that", "these", "those", "what", "which",
        "who", "whom", "whose", "where", "when", "why", "how", "all",
        "any", "both", "each", "few", "more", "most", "other", "some",
        "such", "no", "nor", "not", "only", "own", "same", "so", "than",
        "too", "very", "can", "will", "just", "should", "now", "then"
    ];

    public StopWordsFilter(IEnumerable<string> stopWords)
    {
        _stopWords = new HashSet<string>(
            stopWords.Select(w => w.Trim().ToLowerInvariant()),
            StringComparer.OrdinalIgnoreCase);
    }

    public bool IsStopWord(string word)
    {
        return string.IsNullOrWhiteSpace(word) || _stopWords.Contains(word.Trim());
    }
}
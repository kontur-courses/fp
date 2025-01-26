using MyStemWrapper;
using TagCloud.Excluders;

namespace TagCloud.WordFilters;

public class MyStemWordFilter : IWordFilter
{
    MyStem _myStem;

    private static readonly string[] ForbidenSpeechParts = new[]
    {
        "PR", // предлог
        "PART", // частица
        "CONJ", // союз
        "INTJ" // междометие
    };

    public MyStemWordFilter(MyStem myStem)
    {
        _myStem = myStem;
    }

    public Dictionary<string, int> ExcludeWords(Dictionary<string, int> counts)
    {
        var newCounts = new Dictionary<string, int>();
        foreach (var (word, count) in counts)
        {
            var analysis = _myStem.Analysis(word);
            if (string.IsNullOrEmpty(analysis))
                continue;

            analysis = analysis.Substring(1, analysis.Length - 2);
            var analysisResults = analysis.Split(",");
            var partsOfSpeech = analysisResults[0]
                .Split("=|")
                .Select(part => part.Split("=")[1]);

            if (partsOfSpeech.Any(ForbidenSpeechParts.Contains))
                continue;
            newCounts.Add(word, count);
        }

        return newCounts;
    }

    public static Result<MyStemWordFilter> Create(string pathToExe)
    {
        var myStem = new MyStem
        {
            PathToMyStem = pathToExe,
            Parameters = "-lig"
        };
        try
        {
            myStem.Analysis("тест");
        }
        catch (Exception e)
        {
            return Result.Fail<MyStemWordFilter>(e.Message);
        }

        return new MyStemWordFilter(myStem);
    }
}
using TagCloud.Utility;
using TagCloud.Visualization;
using TagCloud.WordsFilter;
using TagCloud.WordsReader;

namespace TagCloud;

public class TagCloudGenerator(IWordsReader reader, ITagCloudSaver saver, TagCloudBitmapGenerator bitmapGenerator, 
    IEnumerable<IWordsFilter> filters)
{
    private const int MinFontSize = 10;
    private const int MaxFontSize = 80;
    
    public Result<string> GenerateTagCloud() => 
        reader
            .ReadWords()
            .Then(BuildFreqDict)
            .Then(ToWordTagList)
            .Then(bitmapGenerator.GenerateBitmap)
            .Then(saver.Save);
    
    private static Result<List<WordTag>> ToWordTagList(Dictionary<string, int> freqDict) => 
        freqDict.Values.Max().AsResult().Then(
            m => freqDict.Select(p => ToWordTag(p, m)).ToList());
    
    private Result<Dictionary<string, int>> BuildFreqDict(List<string> words) => 
        ApplyFilters(words).Then(wl => wl
            .GroupBy(w => w)
            .OrderByDescending(g => g.Count())
            .ToDictionary(g => g.Key, g => g.Count()));

    private Result<List<string>> ApplyFilters(List<string> words) =>
        filters.Aggregate(words.AsResult(), (c, f) => c.Then(f.ApplyFilter));

    private static int TransformFreqToSize(int freq, int maxFreq) =>
        (int)(MinFontSize + (float)freq / maxFreq * (MaxFontSize - MinFontSize));

    private static WordTag ToWordTag(KeyValuePair<string, int> pair, int maxFreq) => 
        new(pair.Key, TransformFreqToSize(pair.Value, maxFreq));
}
namespace TagsCloudContainer.Lemmatization;

public interface IStemAnalyzer
{
    public Result<List<MyStemWord>> AnalyzeBatch(IEnumerable<string> words);
}
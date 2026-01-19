namespace TagCloudContainer;

public class WordProcessingPipeline : IWordProcessor
{
    private readonly IWordProcessor[] _processors;

    public WordProcessingPipeline(params IWordProcessor[] processors)
    {
        _processors = processors;
    }

    public Result<IEnumerable<string>> Process(IEnumerable<string> words)
    {
        var current = Result<IEnumerable<string>>.Success(words);

        foreach (var processor in _processors)
        {
            if (!current.IsSuccess)
                return current;

            current = processor.Process(current.Value!);
        }

        return current;
    }
}
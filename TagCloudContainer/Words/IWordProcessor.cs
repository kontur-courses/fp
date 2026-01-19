namespace TagCloudContainer;

public interface IWordProcessor
{
    Result<IEnumerable<string>> Process(IEnumerable<string> words);
}
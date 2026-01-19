namespace TagCloudContainer;

public interface IFileReader
{
    Result<IEnumerable<string>> ReadAllWords(string source);
}
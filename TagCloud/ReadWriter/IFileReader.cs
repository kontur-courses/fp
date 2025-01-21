namespace TagCloud.ReadWriter
{
    public interface IFileReader
    {
        Result<IEnumerable<string>> ReadDataFromFile(string path);
    }
}

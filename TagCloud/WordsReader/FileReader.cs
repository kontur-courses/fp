using System.Text;
using TagCloud.Utility;
using TagCloud.WordsReader.Settings;

namespace TagCloud.WordsReader;

public class FileReader(string filepath, Encoding encoding) : BaseFileReader(filepath)
{
    public FileReader(FileReaderSettings settings)
        : this(settings.FilePath, settings.Encoding)
    { }
    
    protected override Result<List<string>> ReadFromExistingFile(string path) => 
        File.ReadAllLines(path, encoding)
            .Select(line => line.Split(" "))
            .SelectMany(arr => arr)
            .ToList(); 
}
using TagCloud.Utility;
using TagCloud.WordsReader.Settings;
using Xceed.Words.NET;

namespace TagCloud.WordsReader;

public class WordFileReader(string filepath) : BaseFileReader(filepath)
{
    public WordFileReader(WordFileReaderSettings settings)
        : this(settings.FilePath)
    { } 
    
    protected override Result<List<string>> ReadFromExistingFile(string path) 
    {
        using var document = DocX.Load(path);
        var paragraphs = document.Paragraphs;
        return paragraphs.Select(p => p.Text).ToList();
    } 
}
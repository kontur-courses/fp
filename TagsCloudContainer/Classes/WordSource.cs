using System.Reflection.Metadata;
using TagsCloudContainer.Classes;

namespace TagsCloudContainer;

public class WordSource : IWordSource
{
    private string _filePath;
    public WordSource(string filePath)
    {
        _filePath = filePath;
    }

    public Result<List<string>> GetWords()
    {
        if (!File.Exists(_filePath))
            return Result.Fail<List<string>>($"File not found: '{_filePath}'");
        
        return Result.Of(() => 
            {
                using var reader = new StreamReader(_filePath);
                var words = new List<string>();
                int lineNumber = 0;
                
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    lineNumber++;
                    
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        return Result.Fail<List<string>>($"Line {lineNumber} is empty. ");
                    }
                    
                    if (line.Contains(' '))
                    {
                        return Result.Fail<List<string>>(
                            $"Line {lineNumber} contains spaces: '{line}'. ");
                    }
                    
                    words.Add(line.Trim());
                }
                
                return ValidateWordList(words);
            })
            .Then(result => result) 
            .ReplaceError(err => $"Cannot read words from '{_filePath}': {err}");
    }

    private static Result<List<string>> ValidateWordList(List<string> words)
    {
        if (words.Count == 0)
            return Result.Fail<List<string>>("File is empty. Add words!");
        
        return Result.Ok(words);
    
    }
}
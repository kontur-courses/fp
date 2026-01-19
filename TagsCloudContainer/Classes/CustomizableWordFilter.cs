using System.Collections.Frozen;

namespace TagsCloudContainer.Classes;

public class CustomizableWordFilter : IWordFilter
{
    public Result<IEnumerable<string>> Filter(IEnumerable<string> words, string excludedWordsFilePath = null)
    {
        if (string.IsNullOrWhiteSpace(excludedWordsFilePath))
        {
            return Result.Ok(words);
        }
        
        return LoadExcludedWords(excludedWordsFilePath)
            .Then(excludedWords => words.Where(w => !excludedWords
                .Contains(w, StringComparer.OrdinalIgnoreCase)));
    }

    private static Result<HashSet<string>> LoadExcludedWords(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return Result.Fail<HashSet<string>>($"File not found: {filePath}");
        }
        
        try
        {
            var excludedWords = File.ReadLines(filePath)
                .Select(line => line.Trim())
                .Where(word => !string.IsNullOrWhiteSpace(word))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            
            return Result.Ok(excludedWords);
        }
        catch (Exception e)
        {
            return Result.Fail<HashSet<string>>($"Error reading file: {e.Message}");
        }
    }
}
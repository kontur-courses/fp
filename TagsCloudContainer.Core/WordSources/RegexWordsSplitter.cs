using System.Text.RegularExpressions;
using TagsCloudContainer.Core.Abstractions;

namespace TagsCloudContainer.Core.WordSources;

public partial class RegexWordsSplitter : IWordsSplitter
{
    [GeneratedRegex(@"[а-яА-Яa-zA-Z0-9]+")]
    private static partial Regex WordRegex();

    public IEnumerable<string> Split(IEnumerable<string> lines)
    {
        foreach (var line in lines)
        {
            foreach (Match match in WordRegex().Matches(line))
            {
                yield return match.Value;
            }
        }
    }
}
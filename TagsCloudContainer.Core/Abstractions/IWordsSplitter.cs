using TagsCloudResult;

namespace TagsCloudContainer.Core.Abstractions;

public interface IWordsSplitter
{
    IEnumerable<string> Split(IEnumerable<string> lines);
}
using TagCloud.Models;

namespace TagCloud.TagCloudService
{
    public interface ITagCloudService
    {
        Result<IEnumerable<WordTag>> GetWordTags(IEnumerable<string> wordsData, IEnumerable<string> boringWords);
    }
}

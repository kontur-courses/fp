namespace TagsCloudContainer.TagBuilder;

public interface ITagCloudBuilder
{
    public Result<List<Tag>> GetTagCloud(
        Dictionary<string, int> frequency,
        int? tagCount,
        int minFontSize,
        int maxFontSize);
}
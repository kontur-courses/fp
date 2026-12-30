using TagsCloudContainer.Core.Abstractions;

namespace TagsCloudContainer.Core.Preprocessors
{
    public class LowerCasePreprocessor : IWordsPreprocessor
    {
        public IEnumerable<string> Prepare(IEnumerable<string> words)
        {
            foreach (var word in words)
                yield return word.ToLowerInvariant();
        }
    }
}

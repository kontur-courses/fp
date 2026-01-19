using System.Drawing;
using TagsCloudContainer.Classes;

namespace TagsCloudContainer;

public interface ICloudBuilder<T> where T : AlgorithmParameters
{
    Result<IEnumerable<WordRectangle>> BuildCloud(
        IEnumerable<string> words, 
        Size targetSize, 
        T parameters);
}
using TagsCloudContainer.Classes;

namespace TagsCloudContainer;

public interface ICloudApplication
{
    Result<None> Run(ApplicationOptions options);
}
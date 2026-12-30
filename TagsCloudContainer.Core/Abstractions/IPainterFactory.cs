using TagsCloudResult;

namespace TagsCloudContainer.Core.Abstractions;

public interface IPainterFactory
{
    Result<IPainter> GetPainter(string painterType, string? color = null);
}
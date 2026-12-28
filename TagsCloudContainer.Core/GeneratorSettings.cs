using System.Drawing;
using TagsCloudContainer.Core.Abstractions;

namespace TagsCloudContainer.Core;

public sealed record GeneratorSettings
{
    public required IPainter Painter { get; init; }
    public required string TextSource { get; init; }
    public required Point TagCloudCenter { get; init; }
}
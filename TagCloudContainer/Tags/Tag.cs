using System.Drawing;

namespace TagCloudContainer;

public record Tag(
    string Word,
    int FontSize,
    Rectangle Rectangle,
    Color Color
);
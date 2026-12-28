using System.Drawing;
using TagsCloudContainer.Core.Abstractions;
using TagsCloudContainer.Core.Painters;
using TagsCloudResult;

namespace TagsCloudContainer.Core.Factories;

public class PainterFactory : IPainterFactory
{
    private readonly IEnumerable<IPainter> painters;

    public PainterFactory(IEnumerable<IPainter> painters)
    {
        this.painters = painters;
    }

    public Result<IPainter> GetPainter(string painterType, string? color = null)
    {
        if (color != null)
        {
            var colorResult = ParseColor(color);
            if (!colorResult.IsSuccess)
                return Result.Fail<IPainter>(colorResult.Error);

            return Result.Ok<IPainter>(new SolidColorPainter(colorResult.GetValueOrThrow()));
        }

        var painter = painters.FirstOrDefault(p =>
            p.Name.Equals(painterType, StringComparison.OrdinalIgnoreCase));

        if (painter == null)
        {
            var available = string.Join(", ", painters.Select(p => p.Name));
            return Result.Fail<IPainter>($"Неизвестный тип '{painterType}'. Доступные: {available}");
        }

        return Result.Ok(painter);
    }

    private static Result<Color> ParseColor(string color)
    {
        if (string.IsNullOrWhiteSpace(color))
            return Result.Fail<Color>("Цвет не указан. Используйте название или HEX");

        var trimmed = color.Trim();

        if (trimmed.StartsWith('#'))
        {
            if (!IsValidHex(trimmed))
                return Result.Fail<Color>($"Цвет '{color}' не распознан. Используйте название или HEX (#FF0000)");

            var parsed = ColorTranslator.FromHtml(trimmed);
            if (parsed.IsEmpty)
                return Result.Fail<Color>($"Цвет '{color}' не распознан. Используйте название или HEX (#FF0000)");

            return Result.Ok(parsed);
        }

        if (trimmed.Equals("Empty", StringComparison.OrdinalIgnoreCase))
            return Result.Ok(Color.Empty);

        var named = Color.FromName(trimmed);
        if (named.IsEmpty || !named.IsKnownColor)
            return Result.Fail<Color>($"Цвет '{color}' не распознан. Используйте название или HEX (#FF0000)");

        return Result.Ok(named);
    }

    private static bool IsValidHex(string value)
    {
        if (value.Length != 4 && value.Length != 7)
            return false;

        for (var i = 1; i < value.Length; i++)
        {
            if (!Uri.IsHexDigit(value[i]))
                return false;
        }

        return true;
    }
}
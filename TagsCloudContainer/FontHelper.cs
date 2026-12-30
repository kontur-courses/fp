using System.Drawing;
using TagsCloudResult;

namespace TagsCloudContainer;

public static class FontHelper
{
    private const float MaxFontSize = 2048f;

    public static Result<Font> CreateFont(string family, float size)
    {
        if (string.IsNullOrWhiteSpace(family))
            return Result.Fail<Font>("Имя шрифта не указано. Используйте --font <name>, например: --font Arial");

        if (size <= 0)
            return Result.Fail<Font>($"Размер шрифта должен быть положительным, получено: {size}");

        if (size > MaxFontSize)
            return Result.Fail<Font>($"Размер шрифта слишком большой: {size}. Максимум — {MaxFontSize}");

        if (float.IsNaN(size) || float.IsInfinity(size))
            return Result.Fail<Font>($"Размер шрифта должен быть конечным числом, получено: {size}");

        if (family.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            return Result.Fail<Font>($"Имя шрифта '{family}' содержит недопустимые символы");

        var installedFamilies = FontFamily.Families;
        var matchedFamily = installedFamilies.FirstOrDefault(f => f.Name.Equals(family, StringComparison.OrdinalIgnoreCase));

        if (matchedFamily == null)
        {
            var available = string.Join(", ", installedFamilies
                .Take(10)
                .Select(f => f.Name));
            return Result.Fail<Font>($"Шрифт '{family}' не найден в системе");
        }

        return Result.Ok(new Font(matchedFamily, size));
    }
}
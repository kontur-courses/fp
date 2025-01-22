using System.Drawing;
using TagCloud.Config;
using TagCloud.ReadWriter;

namespace TagCloud.UI
{
    public static class Handlers
    {
        public static Result<int> ParseInt(string input) => Result.Of(() => int.Parse(input));

        public static Result<string> GetPath(string input)
        {
            return File.Exists(input) ? Result.Ok(input) : Result.Fail<string>(Messages.FileNotFound);
        }

        public static Result<Color> GetColorFromName(string input)
        {
            var color = Color.FromName(input);
            return color.IsKnownColor ? Result.Ok(color) : Result.Fail<Color>(Messages.UnknownColor);
        }

        public static Result<string> GetFontFamilyName(string input)
        {
            return FontFamily.Families.Any(x => x.Name == input) ? Result.Ok(input) : Result.Fail<string>(Messages.UnknownFontFamilyName);
        }

        public static Result<TEnum> ParseEnum<TEnum>(string input) => Result.Of(() => (TEnum)Enum.Parse(typeof(TEnum), input));

        public static Result<Action<AppConfig, IReadWriter>> ParseCustomConfig(string input)
        {
            if (input != Messages.Yes && input != Messages.No)
                return Result.Fail<Action<AppConfig, IReadWriter>>(Messages.BadFormat);

            return input == Messages.No ? Result.Ok(HandlersConfig.SetCustomConfig) : Result.Ok(HandlersConfig.SetDefaultConfig);
        }
    }
}

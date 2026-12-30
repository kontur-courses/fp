using CommandLine;
using TagsCloudResult;

namespace TagsCloudContainer
{
    public class Options
    {
        [Option('i', "input", Required = true, HelpText = "Path to input file (.txt or .docx)")]
        public string InputPath { get; set; } = null!;

        [Option('o', "output", Default = "Examples/Images/cloud.png", HelpText = "Path to output PNG file")]
        public string OutputPath { get; set; } = "Examples/Images/cloud.png";

        [Option('w', "width", Default = 1200, HelpText = "Image width")]
        public int Width { get; set; }

        [Option('h', "height", Default = 1000, HelpText = "Image height")]
        public int Height { get; set; }

        [Option("font", Default = "Arial", HelpText = "Font family")]
        public string FontFamily { get; set; } = "Arial";

        [Option("font-size", Default = 12f, HelpText = "Base font size")]
        public float FontSize { get; set; }

        [Option("painter", Default = "random", HelpText = "Color painter algorithm: random, gradient")]
        public string PainterType { get; set; } = "random";

        [Option("color", HelpText = "Solid color for all words (e.g., Red, Green, #FF0000)")]
        public string? Color { get; set; }

        public Result<string> GetFullInputPath()
        {
            if (string.IsNullOrWhiteSpace(InputPath))
                return Result.Fail<string>("Путь к входному файлу не указан. Используйте -i <path>");

            var fullPathResult = NormalizePath(InputPath, "входному");
            if (!fullPathResult.IsSuccess)
                return fullPathResult;

            var fullPath = fullPathResult.GetValueOrThrow();
            if (!File.Exists(fullPath))
                return Result.Fail<string>( $"Входной файл '{fullPath}' не найден. Проверьте путь и попробуйте снова");

            return Result.Ok(fullPath);
        }

        public Result<string> GetFullOutputPath()
        {
            if (string.IsNullOrWhiteSpace(OutputPath))
                return Result.Fail<string>("Путь к выходному файлу не указан. Используйте -o <path>");

            var fullPathResult = NormalizePath(OutputPath, "выходному");
            if (!fullPathResult.IsSuccess)
                return fullPathResult;

            var fullPath = fullPathResult.GetValueOrThrow();

            var ensureDirResult = EnsureDirectoryExists(fullPath);
            if (!ensureDirResult.IsSuccess)
                return Result.Fail<string>(ensureDirResult.Error);

            return Result.Ok(fullPath);
        }

        private static Result<string> NormalizePath(string path, string pathKind)
        {
            var invalidChars = Path.GetInvalidPathChars();
            if (path.IndexOfAny(invalidChars) >= 0)
                return Result.Fail<string>($"Путь содержит недопустимые символы: '{path}'");

            try
            {
                var fullPath = Path.IsPathRooted(path)
                    ? path
                    : Path.GetFullPath(path);
                return Result.Ok(fullPath);
            }
            catch (Exception ex) when (ex is PathTooLongException
                or NotSupportedException or System.Security.SecurityException)
            {
                return Result.Fail<string>($"Слишком длинный путь к файлу '{path}': {ex.Message}");
            }
        }

        private static Result<bool> EnsureDirectoryExists(string filePath)
        {
            var directory = Path.GetDirectoryName(filePath);
            if (string.IsNullOrEmpty(directory) || Directory.Exists(directory))
                return Result.Ok(true);

            try
            {
                Directory.CreateDirectory(directory);
                return Result.Ok(true);
            }
            catch (UnauthorizedAccessException)
            {
                return Result.Fail<bool>($"Нет прав на создание директории для '{filePath}'");
            }
            catch (IOException ex)
            {
                return Result.Fail<bool>($"Не удалось создать директорию для '{filePath}': {ex.Message}");
            }
        }
    }
}
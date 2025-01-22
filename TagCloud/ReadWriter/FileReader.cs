namespace TagCloud.ReadWriter
{
    public class FileReader : IFileReader
    {
        public Result<IEnumerable<string>> ReadDataFromFile(string path)
        {
            //if(!File.Exists(path))
            //    return Result.Fail<IEnumerable<string>>($"Файл {path} не найден");

            return Result.Of(() => File.ReadAllLines(path).Select(line => line.Trim().ToLower())).RefineError($"Ошибка при чтении файла: {path}");
        }
    }
}

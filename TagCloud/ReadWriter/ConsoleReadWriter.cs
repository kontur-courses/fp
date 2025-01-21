namespace TagCloud.ReadWriter
{
    public class ConsoleReadWriter : IReadWriter
    {
        public TOut ReadLine<TOut>(string beforeInput, Func<string, Result<TOut>> convert)
        {
            while (true)
            {
                try
                {
                    WriteLine(beforeInput);

                    var input = Console.ReadLine().Trim();

                    var result = convert(input);

                    if (result.IsSuccess)
                        return result.Value;

                    WriteLine(result.Error);
                }
                catch (Exception ex)
                {
                    WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        public void WriteLine(string input) => Console.WriteLine(input);
    }
}

namespace TagCloudContainer;

public class ConsoleAppRunner : IApplicationRunner
{
    private readonly TagCloudGenerator _generator;

    public ConsoleAppRunner(TagCloudGenerator generator)
    {
        _generator = generator;
    }

    public void Run()
    {
        var result = _generator.Generate();

        if (!result.IsSuccess)
            Console.WriteLine(result.Error);
        
        Console.WriteLine("Облако тегов создано");
    }
}
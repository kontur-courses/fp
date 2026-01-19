using TagsCloudContainer.Extensions;

namespace TagsCloudContainer.Classes;

public class CloudApplication : ICloudApplication
{
    private readonly IWordSource _wordSource;
    private readonly IWordsPreprocessor _preprocessor;
    private readonly IWordFilter _wordFilter;
    private readonly ICloudBuilder<SpiralParameters> _cloudBuilder;
    private readonly IImageDrawer _drawer;
    
    public CloudApplication(
        IWordSource wordSource,
        IWordsPreprocessor preprocessor,
        IWordFilter wordFilter,
        ICloudBuilder<SpiralParameters> cloudBuilder,
        IImageDrawer drawer)
    {
        _wordSource = wordSource;
        _preprocessor = preprocessor;
        _wordFilter = wordFilter;
        _cloudBuilder = cloudBuilder;
        _drawer = drawer;
    }
    
    public Result<None> Run(ApplicationOptions options)
    {
        return _wordSource.GetWords()                      
            .Then(words => _preprocessor.Process(words))   
            .Then(words => _wordFilter.Filter(words))      
            .Then(words => BuildCloud(words, options))     
            .RefineError("Failed to generate tag cloud");
    }
    
    private Result<None> BuildCloud(IEnumerable<string> words, ApplicationOptions options)
    {
        return options.AlgorithmParameters.ToSpiralParameters()
            .Then(parameters => _cloudBuilder.BuildCloud(words, options.Size, parameters)) 
            .Then(wordRectangles => CreateDrawerOptions(wordRectangles, options))          
            .Then(drawerOptions => _drawer.GenerateImage(drawerOptions));                  
    }
    
    private Result<ImageDrawerOptions> CreateDrawerOptions(
        IEnumerable<WordRectangle> wordRectangles, 
        ApplicationOptions options)
    {
        return Result.Of(() =>
        {
            return new ImageDrawerOptions(
                wordRectangles, 
                options.OutputFile, 
                options.Font, 
                options.FontColor, 
                options.BackgroundColor, 
                options.Size);
        }, "Failed to create drawer options");
    }
}

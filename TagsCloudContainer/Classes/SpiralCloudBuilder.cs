using System.Drawing;
using TagsCloudContainer;
using TagsCloudContainer.Classes;
using TagsCloudContainer.Extensions;
using TagsCloudVisualization;

public class SpiralCloudBuilder : ICloudBuilder<SpiralParameters>
{
    private readonly IFontMeasurer _fontMeasurer;
    
    public SpiralCloudBuilder(IFontMeasurer fontMeasurer)
    {
        _fontMeasurer = fontMeasurer;
    }
    
    public Result<IEnumerable<WordRectangle>> BuildCloud(IEnumerable<string> words, Size targetSize, SpiralParameters spiralParameters)
    {
        var layouter = new CircularCloudLayouter(targetSize, spiralParameters.ACoef, spiralParameters.StartAngle);
        
        Dictionary<string, int> wordFreq = new();
        var rectangles = new List<WordRectangle>();
        
        foreach (var word in words)
        {
            wordFreq.Increment(word);
        }
        var sortedWords = wordFreq.OrderByDescending(pair => pair.Value).ToList();
        if (sortedWords.Count == 0)
        {
            return Result.Fail<IEnumerable<WordRectangle>>("No valid words to create cloud");
        }
        
        foreach (var word in sortedWords)
        {
            if (string.IsNullOrEmpty(word.Key))
            {
                continue;
            }
            int fontSize = CalculateFontSize(word.Value, targetSize, sortedWords.Count);
            Size wordSize = _fontMeasurer.MeasureWord(word.Key, fontSize);

            float maxRatio = 0.5f; 
            
            if (wordSize.Width > targetSize.Width || wordSize.Height > targetSize.Height)
            {
                return Result.Fail<IEnumerable<WordRectangle>>($"Word '{word}' exceeds the image area size");
            }
            
            while (wordSize.Width > targetSize.Width * maxRatio || wordSize.Height > targetSize.Height * maxRatio)
            {
                fontSize = (int)(fontSize * 0.7);
                wordSize = _fontMeasurer.MeasureWord(word.Key, fontSize);
            }
            
            var rectangleResult = layouter.PutNextRectangle(wordSize);
            
            if (!rectangleResult.IsSuccess)
            {
                return Result.Fail<IEnumerable<WordRectangle>>(
                    $"Cannot place word '{word.Key}': {rectangleResult.Error}");
            }
            
            var rectangle = rectangleResult.Value;
            rectangles.Add(new WordRectangle(rectangle, word.Key, fontSize));
        }
        
        return rectangles;
    }
    
    private int CalculateFontSize(int frequency, Size targetSize, int totalWords)
    {
        const float baseSize = 20f;
        const float referenceSize = 400f; 
        const float referenceWords = 10f; 
        const float frequencyMultiplier = 2f;
        
        float wordsFactor = referenceWords / totalWords;
        float sizeFactor = Math.Min(targetSize.Width, targetSize.Height) / referenceSize;
        int baseFont = (int)(baseSize * sizeFactor * wordsFactor);
        float fontSize = baseFont + frequency * frequencyMultiplier;
        
        return (int)fontSize;
    }
}
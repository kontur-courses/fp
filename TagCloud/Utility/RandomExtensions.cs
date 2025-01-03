using SkiaSharp;

namespace TagCloud.Utility;

public static class RandomExtensions
{
    public static Result<SKSize> NextSkSize(this Random random, int minValue, int maxValue)
    {
        if (minValue <= 0) 
            return Result.Fail<SKSize>($"minValue should be greater than 0, but was {minValue}");
        if (maxValue < minValue) 
            return Result.Fail<SKSize>($"maxValue should be greater than minValue, but was {maxValue} " +
                                       $"with minValue {minValue}");
        
        return Result.Ok(new SKSize(random.Next(minValue, maxValue), random.Next(minValue, maxValue)));
    }
    
    public static SKPoint NextSkPoint(this Random random, int minValue, int maxValue) =>
        new(random.Next(minValue, maxValue), random.Next(minValue, maxValue));
}
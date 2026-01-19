namespace TagCloudContainer;
 
public class LinearFontSizeStrategy : IFontSizeStrategy
{
    private readonly int _min;
    private readonly int _max;

    public LinearFontSizeStrategy(int min = 10, int max = 60)
    {
        _min = min;
        _max = max;
    }

    public int GetFontSize(int frequency)
    {
        return Math.Clamp(_min + frequency * 5, _min, _max);
    }
}
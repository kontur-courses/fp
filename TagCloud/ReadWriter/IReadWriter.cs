namespace TagCloud.ReadWriter
{
    public interface IReadWriter
    {
        TOut ReadLine<TOut>(string beforeInputMsg, Func<string, Result<TOut>> convert);

        void WriteLine(string msg);
    }
}

namespace TagsCloudResult;

public class None
{
    private None() { }
}

public struct Result<T>
{
    public Result(string error, T value = default!)
    {
        Error = error;
        Value = value;
    }

    public string Error { get; }
    internal T Value { get; }

    public T GetValueOrThrow()
    {
        if (IsSuccess) return Value;
        throw new InvalidOperationException($"No value. Only Error {Error}");
    }

    public bool IsSuccess => Error == null;
}

public static class Result
{
    public static Result<T> AsResult<T>(this T value) => Ok(value);
    public static Result<T> Ok<T>(T value) => new(null, value);
    public static Result<T> Fail<T>(string e) => new(e);

    public static Result<T> Of<T>(Func<T> f, string error = null)
    {
        try { return Ok(f()); }
        catch (Exception e) { return Fail<T>(error ?? e.Message); }
    }
    public static Result<TNext> Bind<T, TNext>(this Result<T> result, Func<T, Result<TNext>> next)
    {
        return result.IsSuccess
            ? next(result.GetValueOrThrow())
            : Result.Fail<TNext>(result.Error);
    }
}
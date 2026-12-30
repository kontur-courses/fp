namespace TagsCloudResult;

public class None
{
    private None() { }
}

public class Result
{
    protected Result(string error)
    {
        Error = error;
    }

    public string Error { get; }
    public bool IsSuccess => Error == null;

    public static Result Ok() => new(null);

    public static Result Fail(string error) => new(error);

    public static Result<T> Ok<T>(T value) => new(null, value);

    public static Result<T> Fail<T>(string error) => new(error);

    public static Result<T> Of<T>(Func<T> f, string error = null)
    {
        try { return Ok(f()); }
        catch (Exception e) { return Fail<T>(error ?? e.Message); }
    }

    public static Result Of(Action action, string error = null)
    {
        try { action(); return Ok(); }
        catch (Exception e) { return Fail(error ?? e.Message); }
    }
}

public class Result<T> : Result
{
    private readonly T value;

    public Result(string error, T value = default!) : base(error)
    {
        this.value = value;
    }

    public T GetValueOrThrow()
    {
        if (IsSuccess) return value;
        throw new InvalidOperationException($"No value. Only Error {Error}");
    }
}

public static class ResultExtensions
{
    public static Result<T> AsResult<T>(this T value) => Result.Ok(value);
    public static Result<T> Ok<T>(T value) => new(null, value);
    public static Result<T> Fail<T>(string e) => new(e);

    public static Result<T> Of<T>(Func<T> f, string error = null)
    {
        try { return Ok(f()); }
        catch (Exception e) { return Fail<T>(error ?? e.Message); }
    }

    public static Result Of(Action action, string error = null)
    {
        try { action(); return Result.Ok(); }
        catch (Exception e) { return Result.Fail(error ?? e.Message); }
    }

    public static Result<TNext> Bind<T, TNext>(
        this Result<T> result, Func<T, Result<TNext>> next)
    {
        return result.IsSuccess
            ? next(result.GetValueOrThrow())
            : Result.Fail<TNext>(result.Error);
    }

    public static Result Bind(
        this Result result, Func<Result> next)
    {
        return result.IsSuccess ? next() : Result.Fail(result.Error);
    }
}
namespace TagsCloudContainer;

public class None
{
    private None()
    {
    }
}

public struct Result<T>
{
    public Result(string error, T value = default(T))
    {
        Error = error;
        Value = value;
    }

    public static implicit operator Result<T>(T v) => Result.Ok(v);

    public string Error { get; }
    public T Value { get; }

    public T GetValueOrThrow()
    {
        return IsSuccess ? Value : throw new InvalidOperationException($"No value. Only Error: {Error}");
    }

    public bool IsSuccess => Error == null;
}

public static class Result
{
    public static Result<T> AsResult<T>(this T value) => Ok(value);

    public static Result<T> Ok<T>(T value) => new Result<T>(null, value);
    public static Result<None> Ok() => Ok<None>(default);

    public static Result<T> Fail<T>(string error) => new Result<T>(error);

    public static Result<T> Of<T>(Func<T> f, string error = null)
    {
        try
        {
            return Ok(f());
        }
        catch (Exception e)
        {
            return Fail<T>(error ?? e.Message);
        }
    }

    public static Result<None> OfAction(Action f, string error = null)
    {
        try
        {
            f();
            return Ok();
        }
        catch (Exception e)
        {
            return Fail<None>(error ?? e.Message);
        }
    }

    public static Result<TOutput> Then<TInput, TOutput>(
        this Result<TInput> input,
        Func<TInput, Result<TOutput>> continuation)
    {
        return input.IsSuccess
            ? continuation(input.Value)
            : Fail<TOutput>(input.Error);
    }

    public static Result<TOutput> Then<TInput, TOutput>(
        this Result<TInput> input,
        Func<TInput, TOutput> continuation)
    {
        return input.IsSuccess
            ? Ok(continuation(input.Value))
            : Fail<TOutput>(input.Error);
    }

    public static Result<None> Then<TInput>(
        this Result<TInput> input,
        Action<TInput> continuation)
    {
        return input.IsSuccess
            ? OfAction(() => continuation(input.Value))
            : Fail<None>(input.Error);
    }

    public static TResult Match<T, TResult>(
        this Result<T> result,
        Func<T, TResult> onSuccess,
        Func<string, TResult> onError)
    {
        return result.IsSuccess ? onSuccess(result.Value) : onError(result.Error);
    }

    public static Result<T> OnFail<T>(this Result<T> input, Action<string> handleError)
    {
        if (!input.IsSuccess) handleError(input.Error);
        return input;
    }

    public static Result<T> ReplaceError<T>(this Result<T> input, Func<string, string> replaceError)
    {
        if (input.IsSuccess) return input;
        return Fail<T>(replaceError(input.Error));
    }

    public static Result<T> RefineError<T>(this Result<T> input, string errorMessage)
    {
        return input.ReplaceError(err => errorMessage + ". " + err);
    }
}
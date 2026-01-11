namespace WordsCloudGenerator.models;

public class Result<T>
{
    public bool IsSuccess { get; }
    public T Value { get; }
    public string Error { get; }
    
    private Result(T value, bool isSuccess, string error)
    {
        Value = value;
        IsSuccess = isSuccess;
        Error = error;
    }
    
    public static Result<T> Ok(T value) => new(value, true, null);
    public static Result<T> Fail(string error) => new(default, false, error);
    
    public Result<TResult> Then<TResult>(Func<T, Result<TResult>> func)
        => IsSuccess ? func(Value) : Result<TResult>.Fail(Error);

    public Result Then(Func<T, Result> func)
        => IsSuccess ? func(Value) : Result.Fail(Error);
}

public class Result
{
    public bool IsSuccess { get; }
    public string Error { get; }
    
    private Result(bool isSuccess, string error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }
    
    public static Result Ok() => new(true, null);
    public static Result Fail(string error) => new(false, error);
}
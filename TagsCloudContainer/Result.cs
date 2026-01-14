namespace TagsCloudContainer;

public class Result
{
    public string ErrorMessage { get; }
    public bool IsSuccess => ErrorMessage == null;
    protected Result(string error) => ErrorMessage = error;
    public static Result Success() => new Result(null);
    public static Result Failure(string error) => new Result(error);
}


public class Result<T> : Result
{
    public T Value { get; }
    public string ErrorMessage { get; }
    public bool IsSuccess => ErrorMessage == null;
    
    protected Result(T? value, string? error) : base(error)
    {
        Value = value;
    }
    public static Result<T> Success(T value) => new(value, null);
    public static Result<T> Failure(string errorMessage) => new(default, errorMessage);

    public static Result<T> Of(Func<T> func, string? customError = null)
    {
        try
        {
            return Success(func());
        }
        catch (Exception e)
        {
            return Failure(customError ?? e.Message);
        }
    }
}
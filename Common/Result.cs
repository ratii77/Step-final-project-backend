namespace RATI_SHOP.Common;

public class Result
{
    public int Status { get; set; }
    public string? Message { get; set; }

    protected Result(int status, string? msg)
    {
        Status = status;
        Message = msg;
    }

    public static Result Success() => new(200, null);
    public static Result Failure(int s, string m) => new(s, m);
}

public class Result<T> : Result
{
    public T? Value { get; set; }

    private Result(int status, string? msg, T? value) : base(status, msg)
    {
        Value = value;
    }

    public static Result<T> Success(T value) => new(200, null, value);
    public static new Result<T> Failure(int s, string m) => new(s, m, default);
}
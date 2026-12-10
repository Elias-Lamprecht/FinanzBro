namespace FinanzBro.Application.Common;

public class Result<T>
{
    private Result(ResultCode code, T? data, string? message)
    {
        Code = code;
        Data = data;
        Message = message;
    }

    public ResultCode Code { get; }
    public T? Data { get; }
    public string? Message { get; }

    public bool IsSuccess => Code == ResultCode.Success;

    public static Result<T> Success(T data)
    {
        return new Result<T>(ResultCode.Success, data, null);
    }

    public static Result<T> Failure(ResultCode code, string message)
    {
        return new Result<T>(code, default, message);
    }
}
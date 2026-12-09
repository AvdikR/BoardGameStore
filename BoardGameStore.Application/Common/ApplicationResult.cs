namespace BoardGameStore.Application.Common;

public enum ApplicationErrorCode
{
    InvalidInput,
    ProductNotFound,
    CategoryNotFound,
    ProductInactive,
    InsufficientStock,
    CartNotFound,
    CartEmpty,
    CartItemNotFound,
    OrderNotFound,
    InvalidOrderTransition,
    ConcurrencyConflict,
    StockOverflow
}

public sealed record ApplicationResult<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public ApplicationErrorCode? ErrorCode { get; }
    public string? ErrorMessage { get; }

    private ApplicationResult(
        bool isSuccess,
        T? value,
        ApplicationErrorCode? errorCode,
        string? errorMessage)
    {
        IsSuccess = isSuccess;
        Value = value;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
    }

    public static ApplicationResult<T> Success(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new ApplicationResult<T>(true, value, null, null);
    }

    public static ApplicationResult<T> Failure(ApplicationErrorCode errorCode, string errorMessage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorMessage);
        return new ApplicationResult<T>(false, default, errorCode, errorMessage);
    }
}

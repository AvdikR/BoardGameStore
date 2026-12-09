using BoardGameStore.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace BoardGameStore.API.Common;

public static class ApplicationResultHttpMapper
{
    public static IActionResult Map<T>(
        ApplicationResult<T> result,
        Func<T, IActionResult>? onSuccess = null)
    {
        if (result.IsSuccess)
        {
            var value = result.Value!;
            return onSuccess?.Invoke(value) ?? new OkObjectResult(value);
        }

        var (statusCode, title) = result.ErrorCode switch
        {
            ApplicationErrorCode.InvalidInput => (StatusCodes.Status400BadRequest, "Invalid request"),
            ApplicationErrorCode.ProductNotFound => (StatusCodes.Status404NotFound, "Product not found"),
            ApplicationErrorCode.CategoryNotFound => (StatusCodes.Status404NotFound, "Category not found"),
            ApplicationErrorCode.CartNotFound => (StatusCodes.Status404NotFound, "Cart not found"),
            ApplicationErrorCode.CartItemNotFound => (StatusCodes.Status404NotFound, "Cart item not found"),
            ApplicationErrorCode.OrderNotFound => (StatusCodes.Status404NotFound, "Order not found"),
            ApplicationErrorCode.ProductInactive => (StatusCodes.Status409Conflict, "Product is inactive"),
            ApplicationErrorCode.InsufficientStock => (StatusCodes.Status409Conflict, "Insufficient stock"),
            ApplicationErrorCode.CartEmpty => (StatusCodes.Status409Conflict, "Cart is empty"),
            ApplicationErrorCode.InvalidOrderTransition => (StatusCodes.Status409Conflict, "Invalid order status transition"),
            ApplicationErrorCode.ConcurrencyConflict => (StatusCodes.Status409Conflict, "Concurrency conflict"),
            ApplicationErrorCode.StockOverflow => (StatusCodes.Status409Conflict, "Stock quantity conflict"),
            _ => (StatusCodes.Status500InternalServerError, "Request could not be completed")
        };

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = result.ErrorMessage
        };

        return new ObjectResult(problem)
        {
            StatusCode = statusCode
        };
    }
}

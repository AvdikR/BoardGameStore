using BoardGameStore.Domain.Orders;

namespace BoardGameStore.Application.Orders.Models;

public sealed record CheckoutRequest(
    Guid CartId,
    string FirstName,
    string LastName,
    string Email,
    string? Phone = null);

public sealed record CustomerDetailsResponse(
    string FirstName,
    string LastName,
    string Email,
    string? Phone);

public sealed record OrderItemResponse(
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);

public sealed record OrderResponse(
    Guid Id,
    Guid CustomerId,
    CustomerDetailsResponse CustomerDetails,
    DateTimeOffset CreatedAt,
    OrderStatus Status,
    IReadOnlyList<OrderItemResponse> Items,
    decimal TotalAmount);

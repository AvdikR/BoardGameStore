namespace BoardGameStore.Application.Carts.Models;

public sealed record CartItemResponse(Guid ProductId, int Quantity);

public sealed record CartResponse(
    Guid Id,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    IReadOnlyList<CartItemResponse> Items);

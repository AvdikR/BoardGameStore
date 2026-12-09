using BoardGameStore.Domain.Carts;

namespace BoardGameStore.Application.Carts.Models;

internal static class CartResponseMapper
{
    public static CartResponse Map(Cart cart)
    {
        return new CartResponse(
            cart.Id,
            cart.CreatedAt,
            cart.UpdatedAt,
            cart.Items.Select(item => new CartItemResponse(item.ProductId, item.Quantity)).ToArray());
    }
}

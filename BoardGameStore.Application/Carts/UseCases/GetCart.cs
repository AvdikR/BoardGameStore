using BoardGameStore.Application.Carts.Abstractions;
using BoardGameStore.Application.Carts.Models;
using BoardGameStore.Application.Common;

namespace BoardGameStore.Application.Carts.UseCases;

public sealed class GetCart(ICartRepository cartRepository)
{
    public async Task<ApplicationResult<CartResponse>> ExecuteAsync(
        Guid cartId,
        CancellationToken cancellationToken = default)
    {
        if (cartId == Guid.Empty)
        {
            return ApplicationResult<CartResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                "Cart identifier cannot be empty.");
        }

        var cart = await cartRepository.GetByIdAsync(cartId, cancellationToken);
        if (cart is null)
        {
            return ApplicationResult<CartResponse>.Failure(
                ApplicationErrorCode.CartNotFound,
                $"Cart '{cartId}' was not found.");
        }

        return ApplicationResult<CartResponse>.Success(CartResponseMapper.Map(cart));
    }
}

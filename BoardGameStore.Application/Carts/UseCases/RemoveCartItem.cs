using BoardGameStore.Application.Carts.Abstractions;
using BoardGameStore.Application.Carts.Models;
using BoardGameStore.Application.Common;

namespace BoardGameStore.Application.Carts.UseCases;

public sealed class RemoveCartItem(ICartRepository cartRepository, IUnitOfWork unitOfWork)
{
    public async Task<ApplicationResult<CartResponse>> ExecuteAsync(
        Guid cartId,
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        if (cartId == Guid.Empty || productId == Guid.Empty)
        {
            return ApplicationResult<CartResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                "Cart and product identifiers cannot be empty.");
        }

        var cart = await cartRepository.GetByIdAsync(cartId, cancellationToken);
        if (cart is null)
        {
            return ApplicationResult<CartResponse>.Failure(
                ApplicationErrorCode.CartNotFound,
                $"Cart '{cartId}' was not found.");
        }

        if (!cart.Items.Any(item => item.ProductId == productId))
        {
            return ApplicationResult<CartResponse>.Failure(
                ApplicationErrorCode.CartItemNotFound,
                $"Product '{productId}' is not present in the cart.");
        }

        cart.RemoveItem(productId, DateTimeOffset.UtcNow);
        await cartRepository.UpdateAsync(cart, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ApplicationResult<CartResponse>.Success(CartResponseMapper.Map(cart));
    }
}

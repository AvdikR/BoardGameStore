using BoardGameStore.Application.Carts.Abstractions;
using BoardGameStore.Application.Carts.Models;
using BoardGameStore.Application.Catalog.Abstractions;
using BoardGameStore.Application.Common;

namespace BoardGameStore.Application.Carts.UseCases;

public sealed class SetCartItemQuantity(
    ICartRepository cartRepository,
    IProductRepository productRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<ApplicationResult<CartResponse>> ExecuteAsync(
        Guid cartId,
        Guid productId,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        if (cartId == Guid.Empty || productId == Guid.Empty || quantity <= 0)
        {
            return ApplicationResult<CartResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                "A valid cart, product, and positive quantity are required.");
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

        var product = await productRepository.GetByIdAsync(productId, cancellationToken);
        if (product is null)
        {
            return ApplicationResult<CartResponse>.Failure(
                ApplicationErrorCode.ProductNotFound,
                $"Product '{productId}' was not found.");
        }

        if (!product.IsActive)
        {
            return ApplicationResult<CartResponse>.Failure(
                ApplicationErrorCode.ProductInactive,
                $"Product '{productId}' is inactive.");
        }

        cart.SetItemQuantity(productId, quantity, DateTimeOffset.UtcNow);
        await cartRepository.UpdateAsync(cart, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ApplicationResult<CartResponse>.Success(CartResponseMapper.Map(cart));
    }
}

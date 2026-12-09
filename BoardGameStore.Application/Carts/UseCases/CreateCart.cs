using BoardGameStore.Application.Carts.Abstractions;
using BoardGameStore.Application.Carts.Models;
using BoardGameStore.Application.Common;
using BoardGameStore.Domain.Carts;

namespace BoardGameStore.Application.Carts.UseCases;

public sealed class CreateCart(ICartRepository cartRepository, IUnitOfWork unitOfWork)
{
    public async Task<ApplicationResult<CartResponse>> ExecuteAsync(
        CancellationToken cancellationToken = default)
    {
        var cart = new Cart(DateTimeOffset.UtcNow);
        await cartRepository.AddAsync(cart, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ApplicationResult<CartResponse>.Success(CartResponseMapper.Map(cart));
    }
}

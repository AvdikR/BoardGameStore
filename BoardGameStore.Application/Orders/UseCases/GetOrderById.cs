using BoardGameStore.Application.Common;
using BoardGameStore.Application.Orders.Abstractions;
using BoardGameStore.Application.Orders.Models;

namespace BoardGameStore.Application.Orders.UseCases;

public sealed class GetOrderById(IOrderRepository orderRepository)
{
    public async Task<ApplicationResult<OrderResponse>> ExecuteAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        if (orderId == Guid.Empty)
        {
            return ApplicationResult<OrderResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                "Order identifier cannot be empty.");
        }

        var order = await orderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
        {
            return ApplicationResult<OrderResponse>.Failure(
                ApplicationErrorCode.OrderNotFound,
                $"Order '{orderId}' was not found.");
        }

        return ApplicationResult<OrderResponse>.Success(OrderResponseMapper.Map(order));
    }
}

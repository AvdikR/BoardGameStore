using BoardGameStore.Application.Common;
using BoardGameStore.Application.Orders.Abstractions;
using BoardGameStore.Application.Orders.Models;
using BoardGameStore.Domain.Orders;

namespace BoardGameStore.Application.Orders.UseCases;

public sealed class ConfirmOrder(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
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

        if (order.Status != OrderStatus.Pending)
        {
            return ApplicationResult<OrderResponse>.Failure(
                ApplicationErrorCode.InvalidOrderTransition,
                $"An order in status {order.Status} cannot be confirmed.");
        }

        order.Confirm();
        await orderRepository.UpdateAsync(order, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ApplicationResult<OrderResponse>.Success(OrderResponseMapper.Map(order));
    }
}

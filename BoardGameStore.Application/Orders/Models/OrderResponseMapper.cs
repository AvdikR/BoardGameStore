using BoardGameStore.Domain.Orders;

namespace BoardGameStore.Application.Orders.Models;

internal static class OrderResponseMapper
{
    public static OrderResponse Map(Order order)
    {
        return new OrderResponse(
            order.Id,
            order.CustomerId,
            new CustomerDetailsResponse(
                order.CustomerDetails.FirstName,
                order.CustomerDetails.LastName,
                order.CustomerDetails.Email,
                order.CustomerDetails.Phone),
            order.CreatedAt,
            order.Status,
            order.Items.Select(item => new OrderItemResponse(
                item.ProductId,
                item.ProductName,
                item.UnitPrice.Amount,
                item.Quantity,
                item.LineTotal.Amount)).ToArray(),
            order.TotalAmount.Amount);
    }
}

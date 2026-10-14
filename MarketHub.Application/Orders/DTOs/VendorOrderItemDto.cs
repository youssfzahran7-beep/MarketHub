using System;

namespace MarketHub.Application.Orders.DTOs
{
    public record VendorOrderItemDto(
        Guid OrderItemId,
        Guid OrderId,
        DateTime OrderDate,
        Guid ProductId,
        string ProductName,
        int Quantity,
        decimal UnitPrice,
        decimal TotalEarned,
        string OrderStatus
    );
}

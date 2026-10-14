using MarketHub.Domain.Entityes;
using System;
using System.Collections.Generic;

namespace MarketHub.Application.Orders.DTOs
{
    public record OrderItemDto(
        Guid Id,
        Guid ProductId,
        string ProductName,
        string ProductImageUrl,
        int Quantity,
        decimal UnitPrice,
        decimal SubTotal,
        Guid VendorId
    );

    public record OrderDto(
        Guid Id,
        Guid CustomerId,
        DateTime OrderDate,
        decimal TotalAmount,
        string ShippingAddress,
        string Status,
        List<OrderItemDto> Items
    );
}

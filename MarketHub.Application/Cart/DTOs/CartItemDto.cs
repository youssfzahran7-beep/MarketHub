using System;

namespace MarketHub.Application.Cart.DTOs
{
    public record CartItemDto(
        Guid Id,
        Guid ProductId,
        string ProductName,
        string ProductImageUrl,
        decimal UnitPrice,
        int Quantity,
        decimal SubTotal
    );
}

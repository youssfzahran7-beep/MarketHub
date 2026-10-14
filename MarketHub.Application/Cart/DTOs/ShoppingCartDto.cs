using System;
using System.Collections.Generic;

namespace MarketHub.Application.Cart.DTOs
{
    public record ShoppingCartDto(
        Guid Id,
        Guid CustomerId,
        List<CartItemDto> Items,
        decimal TotalAmount
    );
}

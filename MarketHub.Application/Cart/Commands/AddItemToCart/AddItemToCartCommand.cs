using MarketHub.Application.Cart.DTOs;
using MediatR;
using System;

namespace MarketHub.Application.Cart.Commands.AddItemToCart
{
    public record AddItemToCartCommand(
        Guid ProductId,
        int Quantity
    ) : IRequest<ShoppingCartDto>;
}

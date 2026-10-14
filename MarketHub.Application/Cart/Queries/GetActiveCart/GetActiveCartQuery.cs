using MarketHub.Application.Cart.DTOs;
using MediatR;

namespace MarketHub.Application.Cart.Queries.GetActiveCart
{
    public record GetActiveCartQuery : IRequest<ShoppingCartDto?>;
}

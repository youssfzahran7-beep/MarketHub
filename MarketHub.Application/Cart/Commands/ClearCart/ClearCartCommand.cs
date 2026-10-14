using MediatR;

namespace MarketHub.Application.Cart.Commands.ClearCart
{
    public record ClearCartCommand : IRequest<Unit>;
}

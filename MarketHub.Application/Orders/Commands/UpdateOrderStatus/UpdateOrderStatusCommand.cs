using MarketHub.Domain.Entityes;
using MediatR;
using System;

namespace MarketHub.Application.Orders.Commands.UpdateOrderStatus
{
    public record UpdateOrderStatusCommand(
        Guid OrderId,
        OrderStatus Status
    ) : IRequest<Unit>;
}

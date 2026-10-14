using MarketHub.Application.Orders.DTOs;
using MediatR;
using System;

namespace MarketHub.Application.Orders.Commands.PlaceOrder
{
    public record PlaceOrderCommand(
        string ShippingAddress
    ) : IRequest<OrderDto>;
}

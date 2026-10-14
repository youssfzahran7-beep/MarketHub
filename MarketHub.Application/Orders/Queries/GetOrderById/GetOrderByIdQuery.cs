using MarketHub.Application.Orders.DTOs;
using MediatR;
using System;

namespace MarketHub.Application.Orders.Queries.GetOrderById
{
    public record GetOrderByIdQuery(Guid Id) : IRequest<OrderDto>;
}

using MarketHub.Application.Orders.DTOs;
using MediatR;
using System.Collections.Generic;

namespace MarketHub.Application.Orders.Queries.GetCustomerOrders
{
    public record GetCustomerOrdersQuery : IRequest<List<OrderDto>>;
}

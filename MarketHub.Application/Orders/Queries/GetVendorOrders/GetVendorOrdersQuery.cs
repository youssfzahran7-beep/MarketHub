using MarketHub.Application.Orders.DTOs;
using MediatR;
using System.Collections.Generic;

namespace MarketHub.Application.Orders.Queries.GetVendorOrders
{
    public record GetVendorOrdersQuery : IRequest<List<VendorOrderItemDto>>;
}

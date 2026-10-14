using MarketHub.Application.Interface;
using MarketHub.Application.Orders.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MarketHub.Application.Orders.Queries.GetCustomerOrders
{
    public class GetCustomerOrdersQueryHandler : IRequestHandler<GetCustomerOrdersQuery, List<OrderDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public GetCustomerOrdersQueryHandler(
            IApplicationDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<List<OrderDto>> Handle(GetCustomerOrdersQuery request, CancellationToken cancellationToken)
        {
            var customerId = _currentUserService.UserId;
            if (!customerId.HasValue || customerId.Value == Guid.Empty)
            {
                throw new UnauthorizedAccessException("Customer is not authenticated.");
            }

            var orders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.CustomerId == customerId.Value)
                .OrderByDescending(o => o.OrderDate)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .ToListAsync(cancellationToken);

            return orders.Select(o => new OrderDto(
                o.Id,
                o.CustomerId,
                o.OrderDate,
                o.TotalAmount,
                o.ShippingAddress,
                o.Status.ToString(),
                o.OrderItems.Select(oi => new OrderItemDto(
                    oi.Id,
                    oi.ProductId,
                    oi.Product.Name,
                    oi.Product.ImageUrl,
                    oi.Quantity,
                    oi.UnitPrice,
                    oi.UnitPrice * oi.Quantity,
                    oi.Product.VendorId
                )).ToList()
            )).ToList();
        }
    }
}

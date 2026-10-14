using MarketHub.Application.Interface;
using MarketHub.Application.Orders.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MarketHub.Application.Orders.Queries.GetVendorOrders
{
    public class GetVendorOrdersQueryHandler : IRequestHandler<GetVendorOrdersQuery, List<VendorOrderItemDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public GetVendorOrdersQueryHandler(
            IApplicationDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<List<VendorOrderItemDto>> Handle(GetVendorOrdersQuery request, CancellationToken cancellationToken)
        {
            var vendorId = _currentUserService.UserId;
            if (!vendorId.HasValue || vendorId.Value == Guid.Empty)
            {
                throw new UnauthorizedAccessException("Vendor is not authenticated.");
            }

            // استرجاع عناصر الطلبات الخاصة بمنتجات هذا التاجر فقط
            var vendorOrderItems = await _context.OrderItems
                .AsNoTracking()
                .Where(oi => oi.Product.VendorId == vendorId.Value)
                .OrderByDescending(oi => oi.Order.OrderDate)
                .Select(oi => new VendorOrderItemDto(
                    oi.Id,
                    oi.OrderId,
                    oi.Order.OrderDate,
                    oi.ProductId,
                    oi.Product.Name,
                    oi.Quantity,
                    oi.UnitPrice,
                    oi.UnitPrice * oi.Quantity,
                    oi.Order.Status.ToString()
                ))
                .ToListAsync(cancellationToken);

            return vendorOrderItems;
        }
    }
}

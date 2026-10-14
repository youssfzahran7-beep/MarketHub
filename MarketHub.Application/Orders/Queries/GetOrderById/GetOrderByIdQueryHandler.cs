using MarketHub.Application.Interface;
using MarketHub.Application.Orders.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MarketHub.Application.Orders.Queries.GetOrderById
{
    public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public GetOrderByIdQueryHandler(
            IApplicationDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (!userId.HasValue || userId.Value == Guid.Empty)
            {
                throw new UnauthorizedAccessException("User is not authenticated.");
            }

            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken);

            if (order == null)
            {
                throw new KeyNotFoundException($"Order with ID '{request.Id}' was not found.");
            }

            var itemsDto = order.OrderItems.Select(oi => new OrderItemDto(
                oi.Id,
                oi.ProductId,
                oi.Product?.Name ?? string.Empty,
                oi.Product?.ImageUrl ?? string.Empty,
                oi.Quantity,
                oi.UnitPrice,
                oi.UnitPrice * oi.Quantity,
                oi.Product?.VendorId ?? Guid.Empty
            )).ToList();

            return new OrderDto(
                order.Id,
                order.CustomerId,
                order.OrderDate,
                order.TotalAmount,
                order.ShippingAddress,
                order.Status.ToString(),
                itemsDto
            );
        }
    }
}

using MarketHub.Application.Cart.DTOs;
using MarketHub.Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MarketHub.Application.Cart.Queries.GetActiveCart
{
    public class GetActiveCartQueryHandler : IRequestHandler<GetActiveCartQuery, ShoppingCartDto?>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public GetActiveCartQueryHandler(
            IApplicationDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<ShoppingCartDto?> Handle(GetActiveCartQuery request, CancellationToken cancellationToken)
        {
            var customerId = _currentUserService.UserId;
            if (!customerId.HasValue || customerId.Value == Guid.Empty)
            {
                throw new UnauthorizedAccessException("Customer is not authenticated.");
            }

            var cart = await _context.ShoppingCarts
                .AsNoTracking()
                .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId.Value, cancellationToken);

            if (cart == null) return null;

            var itemsDto = cart.Items.Select(i => new CartItemDto(
                i.Id,
                i.ProductId,
                i.Product.Name,
                i.Product.ImageUrl,
                i.Product.Price,
                i.Quantity,
                i.Product.Price * i.Quantity
            )).ToList();

            var total = itemsDto.Sum(i => i.SubTotal);

            return new ShoppingCartDto(cart.Id, cart.CustomerId, itemsDto, total);
        }
    }
}

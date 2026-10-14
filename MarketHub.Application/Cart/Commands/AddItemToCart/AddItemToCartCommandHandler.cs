using MarketHub.Application.Cart.DTOs;
using MarketHub.Application.Interface;
using MarketHub.Domain.Entityes;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MarketHub.Application.Cart.Commands.AddItemToCart
{
    public class AddItemToCartCommandHandler : IRequestHandler<AddItemToCartCommand, ShoppingCartDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public AddItemToCartCommandHandler(
            IApplicationDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<ShoppingCartDto> Handle(AddItemToCartCommand request, CancellationToken cancellationToken)
        {
            var customerId = _currentUserService.UserId;
            if (!customerId.HasValue || customerId.Value == Guid.Empty)
            {
                throw new UnauthorizedAccessException("Customer is not authenticated.");
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);

            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID '{request.ProductId}' was not found.");
            }

            if (product.StockQuantity < request.Quantity)
            {
                throw new InvalidOperationException($"Insufficient stock. Available: {product.StockQuantity}.");
            }

            // جلب سلة العميل الحالية أو إنشاء سلة جديدة
            var cart = await _context.ShoppingCarts
                .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId.Value, cancellationToken);

            if (cart == null)
            {
                cart = new ShoppingCart
                {
                    Id = Guid.NewGuid(),
                    CustomerId = customerId.Value,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                await _context.ShoppingCarts.AddAsync(cart, cancellationToken);
            }

            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == request.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += request.Quantity;
                existingItem.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                var newItem = new CartItem
                {
                    Id = Guid.NewGuid(),
                    ShoppingCartId = cart.Id,
                    ProductId = product.Id,
                    Product = product,
                    Quantity = request.Quantity,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                cart.Items.Add(newItem);
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);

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

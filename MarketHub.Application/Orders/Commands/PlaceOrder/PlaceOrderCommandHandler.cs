using MarketHub.Application.Interface;
using MarketHub.Application.Orders.DTOs;
using MarketHub.Domain.Entityes;
using MarketHub.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MarketHub.Application.Orders.Commands.PlaceOrder
{
    public class PlaceOrderCommandHandler : IRequestHandler<PlaceOrderCommand, OrderDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMediator _mediator;

        public PlaceOrderCommandHandler(
            IApplicationDbContext context,
            ICurrentUserService currentUserService,
            IMediator mediator)
        {
            _context = context;
            _currentUserService = currentUserService;
            _mediator = mediator;
        }

        public async Task<OrderDto> Handle(PlaceOrderCommand request, CancellationToken cancellationToken)
        {
            var customerId = _currentUserService.UserId;
            if (!customerId.HasValue || customerId.Value == Guid.Empty)
            {
                throw new UnauthorizedAccessException("Customer is not authenticated.");
            }

            // استخدام Database Transaction لضمان الذرية (Atomicity)
            using var transaction = await _context.BeginTransactionAsync(cancellationToken);

            try
            {
                // 1. جلب سلة العميل الحالية مع المنتجات
                var cart = await _context.ShoppingCarts
                    .Include(c => c.Items)
                        .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(c => c.CustomerId == customerId.Value, cancellationToken);

                if (cart == null || cart.Items.Count == 0)
                {
                    throw new InvalidOperationException("Cannot place order with an empty shopping cart.");
                }

                // 2. التحقق من توافر الكميات وتحديث المخزون
                // تحميل كل منتجات السلة في استعلام واحد بدل استعلام لكل عنصر
                var productIds = cart.Items.Select(i => i.ProductId).ToList();
                var productsById = await _context.Products
                    .Where(p => productIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id, cancellationToken);

                var orderItems = new List<OrderItem>();
                decimal totalAmount = 0;

                var order = new Order
                {
                    Id = Guid.NewGuid(),
                    CustomerId = customerId.Value,
                    OrderDate = DateTime.UtcNow,
                    ShippingAddress = request.ShippingAddress,
                    Status = OrderStatus.Pending,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                foreach (var cartItem in cart.Items)
                {
                    if (!productsById.TryGetValue(cartItem.ProductId, out var product))
                    {
                        throw new KeyNotFoundException($"Product '{cartItem.ProductId}' is no longer available.");
                    }

                    if (product.StockQuantity < cartItem.Quantity)
                    {
                        throw new InvalidOperationException(
                            $"Insufficient stock for '{product.Name}'. Available: {product.StockQuantity}, Requested: {cartItem.Quantity}.");
                    }

                    // خصم الكمية من المخزون (EF Core سيتحقق من RowVersion عند SaveChangesAsync)
                    product.StockQuantity -= cartItem.Quantity;
                    product.UpdatedAt = DateTime.UtcNow;

                    var itemTotal = product.Price * cartItem.Quantity;
                    totalAmount += itemTotal;

                    var orderItem = new OrderItem
                    {
                        Id = Guid.NewGuid(),
                        OrderId = order.Id,
                        ProductId = product.Id,
                        Product = product,
                        Quantity = cartItem.Quantity,
                        UnitPrice = product.Price, // تثبيت السعر لحظة الشراء
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };

                    orderItems.Add(orderItem);
                }

                order.TotalAmount = totalAmount;
                order.OrderItems = orderItems;

                // 3. إضافة الطلب
                await _context.Orders.AddAsync(order, cancellationToken);

                // 4. إفراغ السلة
                _context.CartItems.RemoveRange(cart.Items);
                cart.Items.Clear();
                cart.UpdatedAt = DateTime.UtcNow;

                // 5. حفظ التغييرات مع اصطياد أخطاء التزامن (Optimistic Concurrency)
                await _context.SaveChangesAsync(cancellationToken);

                // 6. تأكيد المعاملة (Commit Transaction)
                await transaction.CommitAsync(cancellationToken);

                // 7. إطلاق Domain Event في الخلفية
                await _mediator.Publish(new OrderPlacedEvent(order.Id, customerId.Value, totalAmount), cancellationToken);

                var itemsDto = order.OrderItems.Select(oi => new OrderItemDto(
                    oi.Id,
                    oi.ProductId,
                    oi.Product.Name,
                    oi.Product.ImageUrl,
                    oi.Quantity,
                    oi.UnitPrice,
                    oi.UnitPrice * oi.Quantity,
                    oi.Product.VendorId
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
            catch (DbUpdateConcurrencyException ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw new InvalidOperationException(
                    "A concurrency conflict occurred. One or more products were modified or bought by another customer simultaneously. Please review your cart and try again.", ex);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}

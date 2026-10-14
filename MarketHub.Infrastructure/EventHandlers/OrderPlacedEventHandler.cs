using MarketHub.Application.Interface;
using MarketHub.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MarketHub.Infrastructure.EventHandlers
{
    public class OrderPlacedEventHandler : INotificationHandler<OrderPlacedEvent>
    {
        private readonly IApplicationDbContext _context;
        private readonly ILogger<OrderPlacedEventHandler> _logger;

        public OrderPlacedEventHandler(
            IApplicationDbContext context,
            ILogger<OrderPlacedEventHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task Handle(OrderPlacedEvent notification, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Processing OrderPlacedEvent for Order ID: {OrderId}, Total: {TotalAmount:C}",
                notification.OrderId, notification.TotalAmount);

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                        .ThenInclude(p => p.Vendor)
                .FirstOrDefaultAsync(o => o.Id == notification.OrderId, cancellationToken);

            if (order == null)
            {
                _logger.LogWarning("Order {OrderId} not found during event processing.", notification.OrderId);
                return;
            }

            // محاكاة إرسال بريد إلكتروني للعميل
            _logger.LogInformation(
                "[NOTIFICATION] Order Confirmation sent to Customer: {Email} for Order #{OrderId} (Total: {Total:C})",
                order.Customer.Email, order.Id, order.TotalAmount);

            // محاكاة إرسال إشعار لكل تاجر تم شراء منتجات منه
            var vendorGroups = order.OrderItems
                .GroupBy(oi => oi.Product.Vendor)
                .Where(g => g.Key != null);

            foreach (var group in vendorGroups)
            {
                var vendor = group.Key;
                var vendorItemsCount = group.Sum(oi => oi.Quantity);
                var vendorSubtotal = group.Sum(oi => oi.Quantity * oi.UnitPrice);

                _logger.LogInformation(
                    "[NOTIFICATION] Vendor {Email} ({VendorName}) notified: {Count} product(s) sold in Order #{OrderId}. Payout: {Subtotal:C}",
                    vendor.Email, $"{vendor.FristName} {vendor.LastName}", vendorItemsCount, order.Id, vendorSubtotal);
            }
        }
    }
}

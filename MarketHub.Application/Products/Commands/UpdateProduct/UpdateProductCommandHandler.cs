using MarketHub.Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MarketHub.Application.Products.Commands.UpdateProduct
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Unit>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public UpdateProductCommandHandler(
            IApplicationDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var vendorId = _currentUserService.UserId;
            if (!vendorId.HasValue || vendorId.Value == Guid.Empty)
            {
                throw new UnauthorizedAccessException("Vendor is not authenticated.");
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID '{request.Id}' was not found.");
            }

            // التحقق الصارم من ملكية التاجر للمنتج (Multi-Tenant Isolation)
            if (product.VendorId != vendorId.Value)
            {
                throw new UnauthorizedAccessException("You are not authorized to update this product as it belongs to another vendor.");
            }

            // التحقق من وجود التصنيف
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == request.CategoryId, cancellationToken);

            if (!categoryExists)
            {
                throw new KeyNotFoundException($"Category with ID '{request.CategoryId}' was not found.");
            }

            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.StockQuantity = request.StockQuantity;
            product.CategoryId = request.CategoryId;
            product.ImageUrl = request.ImageUrl ?? product.ImageUrl;
            product.UpdatedAt = DateTime.UtcNow;

            if (request.RowVersion != null && request.RowVersion.Length > 0)
            {
                if (_context is DbContext efDbContext)
                {
                    efDbContext.Entry(product).Property(p => p.RowVersion).OriginalValue = request.RowVersion;
                }
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}

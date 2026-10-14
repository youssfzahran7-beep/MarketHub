using MarketHub.Application.Interface;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MarketHub.Application.Products.Commands.DeleteProduct
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Unit>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public DeleteProductCommandHandler(
            IApplicationDbContext context,
            ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var vendorId = _currentUserService.UserId;
            if (!vendorId.HasValue || vendorId.Value == Guid.Empty)
            {
                throw new UnauthorizedAccessException("User is not authenticated.");
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID '{request.Id}' was not found.");
            }

            // التحقق من أن التاجر يملك المنتج
            if (product.VendorId != vendorId.Value)
            {
                throw new UnauthorizedAccessException("You are not authorized to delete this product as it belongs to another vendor.");
            }

            // الحذف الناعم (Soft Delete)
            product.IsDeleted = true;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}

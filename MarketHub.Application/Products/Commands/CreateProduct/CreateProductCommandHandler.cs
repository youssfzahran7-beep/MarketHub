using MarketHub.Application.Interface;
using MarketHub.Domain.Entityes;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MarketHub.Application.Products.Commands.CreateProduct
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public CreateProductCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var vendorId = _currentUserService.UserId;
            if (!vendorId.HasValue || vendorId.Value == Guid.Empty)
            {
                throw new UnauthorizedAccessException("User is not authenticated or Vendor ID is missing from the token.");
            }

            var categoryExists = await _unitOfWork.Categories
                .AnyAsync(c => c.Id == request.CategoryId, cancellationToken);

            if (!categoryExists)
            {
                throw new KeyNotFoundException($"Category with ID '{request.CategoryId}' was not found.");
            }

            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                StockQuantity = request.StockQuantity,
                ImageUrl = request.ImageUrl ?? string.Empty,
                CategoryId = request.CategoryId,
                VendorId = vendorId.Value,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Products.AddAsync(product, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return product.Id;
        }
    }
}

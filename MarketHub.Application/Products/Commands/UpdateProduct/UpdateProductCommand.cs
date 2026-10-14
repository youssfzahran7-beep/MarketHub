using MediatR;
using System;

namespace MarketHub.Application.Products.Commands.UpdateProduct
{
    public record UpdateProductCommand(
        Guid Id,
        string Name,
        string Description,
        decimal Price,
        int StockQuantity,
        Guid CategoryId,
        string? ImageUrl = null,
        byte[]? RowVersion = null
    ) : IRequest<Unit>;
}

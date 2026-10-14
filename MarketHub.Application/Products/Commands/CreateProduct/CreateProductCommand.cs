using MediatR;
using System;

namespace MarketHub.Application.Products.Commands.CreateProduct
{
    public record CreateProductCommand(
        string Name,
        string Description,
        decimal Price,
        int StockQuantity,
        Guid CategoryId,
        string? ImageUrl = null
    ) : IRequest<Guid>;
}

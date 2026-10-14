using System;

namespace MarketHub.Application.Products.DTOs
{
    public record ProductDto(
        Guid Id,
        string Name,
        string Description,
        decimal Price,
        int StockQuantity,
        string ImageUrl,
        Guid CategoryId,
        string CategoryName,
        Guid VendorId
    );
}

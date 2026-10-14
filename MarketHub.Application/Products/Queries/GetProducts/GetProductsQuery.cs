using MarketHub.Application.Common.Models;
using MarketHub.Application.Products.DTOs;
using MediatR;
using System;

namespace MarketHub.Application.Products.Queries.GetProducts
{
    public record GetProductsQuery(
        int PageNumber = 1,
        int PageSize = 10,
        Guid? CategoryId = null,
        string? SearchTerm = null
    ) : IRequest<PagedResult<ProductDto>>;
}

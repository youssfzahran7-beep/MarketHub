using MarketHub.Application.Products.DTOs;
using MediatR;
using System;

namespace MarketHub.Application.Products.Queries.GetProductById
{
    public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto>;
}

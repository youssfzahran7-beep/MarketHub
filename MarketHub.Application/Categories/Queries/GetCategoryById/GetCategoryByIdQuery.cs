using MarketHub.Application.Categories.DTOs;
using MediatR;
using System;

namespace MarketHub.Application.Categories.Queries.GetCategoryById
{
    public record GetCategoryByIdQuery(Guid Id) : IRequest<CategoryDto>;
}

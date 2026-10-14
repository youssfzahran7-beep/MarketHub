using MarketHub.Application.Categories.DTOs;
using MediatR;
using System.Collections.Generic;

namespace MarketHub.Application.Categories.Queries.GetCategories
{
    public record GetCategoriesQuery : IRequest<List<CategoryDto>>;
}

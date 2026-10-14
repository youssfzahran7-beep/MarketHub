using MediatR;
using System;

namespace MarketHub.Application.Categories.Commands.CreateCategory
{
    public record CreateCategoryCommand(
        string Name,
        string Description
    ) : IRequest<Guid>;
}

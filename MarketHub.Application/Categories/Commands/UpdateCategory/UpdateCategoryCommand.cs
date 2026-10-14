using MediatR;
using System;

namespace MarketHub.Application.Categories.Commands.UpdateCategory
{
    public record UpdateCategoryCommand(
        Guid Id,
        string Name,
        string Description
    ) : IRequest<Unit>;
}

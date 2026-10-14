using System;

namespace MarketHub.Application.Categories.DTOs
{
    public record CategoryDto(
        Guid Id,
        string Name,
        string Description
    );
}

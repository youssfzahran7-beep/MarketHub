using System;

namespace MarketHub.Application.Authentication.Response
{
    public record AuthResponse(
        Guid UserId,
        string FirstName,
        string LastName,
        string Email,
        string Token,
        string RefreshToken,
        DateTime RefreshTokenExpiration
    );
}

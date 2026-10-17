using MarketHub.Application.Authentication.Response;
using MediatR;

namespace MarketHub.Application.Authentication.Refresh
{
    public record RefreshTokenCommand(
        string Token
    ) : IRequest<AuthResponse>;
}

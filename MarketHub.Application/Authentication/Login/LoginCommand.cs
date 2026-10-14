using MarketHub.Application.Authentication.Response;
using MediatR;

namespace MarketHub.Application.Authentication.Login
{
    public record LoginCommand(
        string Email,
        string Password
    ) : IRequest<AuthResponse>;
}

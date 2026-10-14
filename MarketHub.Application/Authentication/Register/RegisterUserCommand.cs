using MarketHub.Application.Authentication.Response;
using MediatR;

namespace MarketHub.Application.Authentication.Register
{
    public record RegisterUserCommand(
        string FirstName,
        string LastName,
        string Email,
        string Password,
        string Role = "user" // افتراضياً يكون مستخدم عادي
    ) : IRequest<AuthResponse>;
}

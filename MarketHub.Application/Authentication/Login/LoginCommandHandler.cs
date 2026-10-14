using MarketHub.Application.Interface;
using MarketHub.Application.Authentication.Response;
using MarketHub.Domain.Entityes;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Security.Authentication;
using System.Threading;
using System.Threading.Tasks;

namespace MarketHub.Application.Authentication.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtProvider _jwtProvider;

        public LoginCommandHandler(UserManager<ApplicationUser> userManager, IJwtProvider jwtProvider)
        {
            _userManager = userManager;
            _jwtProvider = jwtProvider;
        }

        public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            
            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                throw new AuthenticationException("Invalid email or password.");
            }

            var roles = await _userManager.GetRolesAsync(user);

            var token = _jwtProvider.GenerateToken(user, roles);
            var refreshToken = _jwtProvider.GenerateRefreshToken();

            user.RefreshTokens.Add(new RefreshToken
            {
                Token = refreshToken,
                ExpiresOn = DateTime.UtcNow.AddDays(7)
            });
            
            await _userManager.UpdateAsync(user);

            return new AuthResponse(
                user.Id,
                user.FristName,
                user.LastName,
                user.Email,
                token,
                refreshToken,
                DateTime.UtcNow.AddDays(7)
            );
        }
    }
}

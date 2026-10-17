using MarketHub.Application.Authentication.Response;
using MarketHub.Application.Interface;
using MarketHub.Domain.Entityes;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Authentication;
using System.Threading;
using System.Threading.Tasks;

namespace MarketHub.Application.Authentication.Refresh
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponse>
    {
        private readonly IApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtProvider _jwtProvider;

        public RefreshTokenCommandHandler(
            IApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IJwtProvider jwtProvider)
        {
            _context = context;
            _userManager = userManager;
            _jwtProvider = jwtProvider;
        }

        public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var storedToken = await _context.RefreshTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Token == request.Token, cancellationToken);

            if (storedToken == null || !storedToken.IsActive)
                throw new AuthenticationException("Invalid or expired refresh token.");

            // Revoke (rotate) the used refresh token so it can never be replayed
            storedToken.RevokedOn = DateTime.UtcNow;

            var user = storedToken.User;
            var roles = await _userManager.GetRolesAsync(user);

            var token = _jwtProvider.GenerateToken(user, roles);
            var refreshToken = _jwtProvider.GenerateRefreshToken();

            user.RefreshTokens.Add(new RefreshToken
            {
                Token = refreshToken,
                ExpiresOn = DateTime.UtcNow.AddDays(7)
            });

            await _context.SaveChangesAsync(cancellationToken);

            return new AuthResponse(
                user.Id,
                user.FristName,
                user.LastName,
                user.Email ?? string.Empty,
                token,
                refreshToken,
                DateTime.UtcNow.AddDays(7)
            );
        }
    }
}

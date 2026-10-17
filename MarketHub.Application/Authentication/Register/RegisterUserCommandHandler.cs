using MarketHub.Application.Interface;
using MarketHub.Application.Authentication.Response;
using MarketHub.Domain.Entityes;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MarketHub.Application.Authentication.Register
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, AuthResponse>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtProvider _jwtProvider;

        public RegisterUserCommandHandler(UserManager<ApplicationUser> userManager, IJwtProvider jwtProvider)
        {
            _userManager = userManager;
            _jwtProvider = jwtProvider;
        }

        public async Task<AuthResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            // Admin accounts are only created by Seeding — never allow self-registration
            if (request.Role != "Vendor" && request.Role != "User")
                throw new InvalidOperationException("Invalid role. Allowed roles: Vendor, User.");

            //var existingUser = await _userManager.FindByEmailAsync(request.Email);
            //if (existingUser != null)
            //    throw new Exception("Email is already in use."); 

            var user = new ApplicationUser
            {
                FristName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                UserName = request.Email
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Failed to create user: {errors}");
            }

            // إضافة المستخدم إلى الدور المطلوب
            await _userManager.AddToRoleAsync(user, request.Role);

            // جلب الأدوار لوضعها في التوكن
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

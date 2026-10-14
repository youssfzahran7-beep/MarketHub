using MarketHub.Domain.Entityes;
using System.Collections.Generic;

namespace MarketHub.Application.Interface
{
    public interface IJwtProvider
    {
        string GenerateToken(ApplicationUser user, IList<string> roles);
        string GenerateRefreshToken();
    }
}

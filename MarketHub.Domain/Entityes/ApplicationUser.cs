using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace MarketHub.Domain.Entityes
{
    public  class ApplicationUser:IdentityUser<Guid>
    {
        public string FristName { get; set; }
        public string LastName { get; set; }
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    }
}

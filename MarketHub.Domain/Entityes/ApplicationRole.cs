using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace MarketHub.Domain.Entityes
{
    public  class ApplicationRole: IdentityRole<Guid>
    {

        public ApplicationRole() : base() { }
        public ApplicationRole(string RoleName) : base(RoleName) { }


    }
}

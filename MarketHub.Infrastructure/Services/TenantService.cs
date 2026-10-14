using MarketHub.Application.Interface;
using Microsoft.AspNetCore.Http;
using System;
using System.Security.Claims;

namespace MarketHub.Infrastructure.Services
{
    public class TenantService : ITenantService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public bool TenantFilterEnabled { get; set; } = true;

        public TenantService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid? CurrentVendorId
        {
            get
            {
                var user = _httpContextAccessor.HttpContext?.User;
                if (user == null || !user.Identity?.IsAuthenticated == true) return null;

                // إذا كان المستخدم تاجراً، فمعرف التاجر هو معرف المستخدم نفسه
                if (user.IsInRole("Vendor"))
                {
                    var idClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                               ?? user.FindFirst("sub")?.Value;

                    return Guid.TryParse(idClaim, out var id) ? id : null;
                }

                // يمكن للمدير (Admin) تمرير Header باسم X-Vendor-Id لمحاكاة متجر تاجر معين
                if (user.IsInRole("Admin"))
                {
                    if (_httpContextAccessor.HttpContext?.Request.Headers.TryGetValue("X-Vendor-Id", out var headerValue) == true)
                    {
                        if (Guid.TryParse(headerValue.ToString(), out var adminSpecifiedVendorId))
                        {
                            return adminSpecifiedVendorId;
                        }
                    }
                }

                return null;
            }
        }

        public bool IsVendor => _httpContextAccessor.HttpContext?.User?.IsInRole("Vendor") ?? false;

        public bool IsAdmin => _httpContextAccessor.HttpContext?.User?.IsInRole("Admin") ?? false;
    }
}

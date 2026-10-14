using System;

namespace MarketHub.Application.Interface
{
    public interface ITenantService
    {
        Guid? CurrentVendorId { get; }
        bool IsVendor { get; }
        bool IsAdmin { get; }
        bool TenantFilterEnabled { get; set; }
    }
}

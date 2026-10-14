using System;

namespace MarketHub.Domain.Entityes
{
    /// <summary>
    /// علامة (Marker Interface) للكيانات التي تخص تاجراً محدداً لعزل البيانات (Multi-Tenancy)
    /// </summary>
    public interface IMustHaveVendor
    {
        Guid VendorId { get; set; }
    }
}

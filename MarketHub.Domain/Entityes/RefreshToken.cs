using System;
using System.Collections.Generic;
using System.Text;

namespace MarketHub.Domain.Entityes
{
    public  class RefreshToken:BaseEntity
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresOn { get; set; }
        public DateTime? RevokedOn { get; set; }

        // خصائص محسوبة (Calculated Properties) لمعرفة حالة التوكن
        public bool IsExpired => DateTime.UtcNow >= ExpiresOn;
        public bool IsActive => RevokedOn == null && !IsExpired;

        public Guid UserId { get; set; }
        public virtual ApplicationUser User { get; set; } = null!;
    }
}

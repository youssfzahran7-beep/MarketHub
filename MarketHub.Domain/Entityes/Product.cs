using System;

namespace MarketHub.Domain.Entityes
{
    public class Product : BaseEntity, IMustHaveVendor
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        
        // مسار الصورة بعد رفعها
        public string ImageUrl { get; set; } = string.Empty; 
        
        // الكمية المتاحة في المخزون
        public int StockQuantity { get; set; }

        // خاصية قفل التزامن التفاؤلي (Optimistic Concurrency)
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        // --- العلاقات (Foreign Keys) ---

        // 1. علاقة المنتج بالتصنيف
        public Guid CategoryId { get; set; }
        public virtual Category Category { get; set; } = null!;

        // 2. علاقة المنتج بالتاجر (Vendor)
        public Guid VendorId { get; set; }
        public virtual ApplicationUser Vendor { get; set; } = null!;
    }
}

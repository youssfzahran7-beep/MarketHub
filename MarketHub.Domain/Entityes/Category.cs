using System;
using System.Collections.Generic;

namespace MarketHub.Domain.Entityes
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
        // Navigation Property: علاقة 1-to-Many مع المنتجات
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}

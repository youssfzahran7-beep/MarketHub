using System;
using System.Collections.Generic;

namespace MarketHub.Domain.Entityes
{
    public class ShoppingCart : BaseEntity
    {
        public Guid CustomerId { get; set; }
        public virtual ApplicationUser Customer { get; set; } = null!;

        public virtual ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}

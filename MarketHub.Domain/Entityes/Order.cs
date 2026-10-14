using System;
using System.Collections.Generic;

namespace MarketHub.Domain.Entityes
{
    public class Order : BaseEntity
    {
        public Guid CustomerId { get; set; }
        public virtual ApplicationUser Customer { get; set; } = null!;

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public decimal TotalAmount { get; set; }
        public string ShippingAddress { get; set; } = string.Empty;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}

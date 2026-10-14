using System;

namespace MarketHub.Domain.Entityes
{
    public class OrderItem : BaseEntity
    {
        public Guid OrderId { get; set; }
        public virtual Order Order { get; set; } = null!;

        public Guid ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;

        public int Quantity { get; set; }

        // سعر الشراء وقت إتمام الطلب للحفاظ على دقة السجلات التاريخية
        public decimal UnitPrice { get; set; }
    }
}

using HotChocolate;
using HotChocolate.Data;
using MarketHub.Domain.Entityes;
using MarketHub.Infrastructure.Data;
using System.Linq;

namespace MarketHub.Api.GraphQL
{
    public class Query
    {
        /// <summary>
        /// استعلام المنتجات مع دعم الفلترة والترتيب وتحديد الحقول المطلوبة فقط (Projection)
        /// </summary>
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Product> GetProducts([Service] ApplicationDbContext context)
        {
            return context.Products.AsQueryable();
        }

        /// <summary>
        /// استعلام التصنيفات مع دعم الفلترة وعرض المنتجات التابعة لها
        /// </summary>
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Category> GetCategories([Service] ApplicationDbContext context)
        {
            return context.Categories.AsQueryable();
        }

        /// <summary>
        /// استعلام الطلبات المعقد: جلب العميل + تفاصيل الطلب + عناصر الطلب + المنتجات + بيانات التاجر في ريكويست واحد!
        /// </summary>
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<Order> GetOrders([Service] ApplicationDbContext context)
        {
            return context.Orders.AsQueryable();
        }

        /// <summary>
        /// استعلام عناصر الطلب
        /// </summary>
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<OrderItem> GetOrderItems([Service] ApplicationDbContext context)
        {
            return context.OrderItems.AsQueryable();
        }
    }
}

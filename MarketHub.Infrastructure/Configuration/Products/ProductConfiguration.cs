using MarketHub.Domain.Entityes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarketHub.Infrastructure.Configuration.Products
{
    public class ProductConfiguration : IEntityTypeConfiguration<MarketHub.Domain.Entityes.Product>
    {
        public void Configure(EntityTypeBuilder<MarketHub.Domain.Entityes.Product> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Description)
                .HasMaxLength(1000);

            builder.Property(p => p.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            // قفل التزامن التفاؤلي (Optimistic Concurrency)
            builder.Property(p => p.RowVersion)
                .IsRowVersion();

            // إعداد علاقة (1-to-Many) بين التاجر والمنتجات
            builder.HasOne(p => p.Vendor)
                .WithMany(u => u.Products)
                .HasForeignKey(p => p.VendorId)
                .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}

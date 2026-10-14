using MarketHub.Application.Interface;
using MarketHub.Domain.Entityes;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace MarketHub.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>, IApplicationDbContext
    {
        private readonly ITenantService? _tenantService;

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            ITenantService? tenantService = null) : base(options)
        {
            _tenantService = tenantService;
        }

        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        public Task<Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            return Database.BeginTransactionAsync(cancellationToken);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // فرض عزل بيانات التجار (Multi-Tenancy Enforcing) عند الحفظ
            if (_tenantService != null && _tenantService.IsVendor && _tenantService.CurrentVendorId.HasValue)
            {
                foreach (var entry in ChangeTracker.Entries<IMustHaveVendor>())
                {
                    if (entry.State == EntityState.Added)
                    {
                        entry.Entity.VendorId = _tenantService.CurrentVendorId.Value;
                    }
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // ══════════════════════════════════════════════════════════════════════
            // Global Query Filters: الحذف الناعم (Soft Delete) وعزل بيانات التجار (Multi-Tenancy)
            // ══════════════════════════════════════════════════════════════════════
            builder.Entity<Category>().HasQueryFilter(c => !c.IsDeleted);

            builder.Entity<Product>().HasQueryFilter(p =>
                !p.IsDeleted &&
                (_tenantService == null ||
                !_tenantService.TenantFilterEnabled ||
                !_tenantService.IsVendor ||
                p.VendorId == _tenantService.CurrentVendorId));

            builder.Entity<ApplicationUser>().ToTable("Users");
            builder.Entity<ApplicationRole>().ToTable("Roles");
            builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
            builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
            builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
            builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");
            builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");
        }
    }
}

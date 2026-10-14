using MarketHub.Domain.Entityes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MarketHub.Application.Interface
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<Product?> GetProductWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    }
}

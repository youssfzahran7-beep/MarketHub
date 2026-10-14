using MarketHub.Domain.Entityes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MarketHub.Application.Interface
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }
        ICategoryRepository Categories { get; }
        IGenericRepository<T> Repository<T>() where T : BaseEntity;
        Task<int> CompleteAsync(CancellationToken cancellationToken = default);
    }
}

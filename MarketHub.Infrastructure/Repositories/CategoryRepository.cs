using MarketHub.Application.Interface;
using MarketHub.Domain.Entityes;
using MarketHub.Infrastructure.Data;

namespace MarketHub.Infrastructure.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

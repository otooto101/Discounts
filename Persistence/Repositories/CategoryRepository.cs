using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Persistence.Repositories
{
    public class CategoryRepository : BaseRepository<Category, DiscountsDbContext>, ICategoryRepository
    {
        public CategoryRepository(DiscountsDbContext context) : base(context)
        {
        }
    }
}

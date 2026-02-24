using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Persistence.Repositories
{
    public class CustomerRepository : BaseRepository<Customer, DiscountsDbContext>, ICustomerRepository
    {
        public CustomerRepository(DiscountsDbContext context) : base(context)
        {
        }
    }
}

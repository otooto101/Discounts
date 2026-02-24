using Application.Interfaces.Repositories;
using Domain.Entities;

namespace Persistence.Repositories
{
    public class ReservationRepository : BaseRepository<Reservation, DiscountsDbContext>, IReservationRepository
    {
        public ReservationRepository(DiscountsDbContext context) : base(context)
        {
        }
    }
}

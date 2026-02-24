using Application.Common.Models;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public class OfferRepository : BaseRepository<Offer, DiscountsDbContext>, IOfferRepository
    {
        public OfferRepository(DiscountsDbContext context) : base(context)
        {
        }
        public async Task<OfferCounts> GetCountByStatusAsync(ISpecification<Offer> spec, CancellationToken ct)
        {
            var query = ApplySpecification(spec);

            var raw = await query
                .GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync(ct);

            return new OfferCounts
            {
                Approved = raw.FirstOrDefault(x => x.Status == OfferStatus.Active)?.Count ?? 0,
                Pending = raw.FirstOrDefault(x => x.Status == OfferStatus.Pending)?.Count ?? 0,
                Rejected = raw.FirstOrDefault(x => x.Status == OfferStatus.Rejected)?.Count ?? 0
            };
        }

        public async Task<PaginatedList<Offer>> SearchOffersAsync(
            OfferSearchParameters searchParams,
            CancellationToken ct)
        {
            var query = _context.Offers
                .AsNoTracking()
                .Include(x => x.Category)
                .Include(x => x.Inventory)
                .Include(x => x.Merchant)
                .AsQueryable();

            if (searchParams.MerchantId.HasValue)
            {
                query = query.Where(x => x.MerchantId == searchParams.MerchantId.Value);
            }

            if (searchParams.Status.HasValue)
            {
                query = query.Where(x => x.Status == searchParams.Status.Value);
            }
            // !searchParams.IncludeExpired so Admins bypass the customer safety net
            else if (!searchParams.MerchantId.HasValue && !searchParams.IncludeExpired)
            {
                query = query.Where(x => x.Status == OfferStatus.Active && x.EndDate > DateTime.UtcNow);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                query = query.Where(x => EF.Functions.FreeText(x.Title, searchParams.SearchTerm) ||
                                         EF.Functions.FreeText(x.Description, searchParams.SearchTerm));
            }

            if (searchParams.CategoryId.HasValue)
                query = query.Where(x => x.CategoryId == searchParams.CategoryId.Value);

            if (searchParams.MinPrice.HasValue)
                query = query.Where(x => x.DiscountedPrice >= searchParams.MinPrice.Value);

            if (searchParams.MaxPrice.HasValue)
                query = query.Where(x => x.DiscountedPrice <= searchParams.MaxPrice.Value);

            int totalCount = await query.CountAsync(ct);

            query = searchParams.SortBy switch
            {
                OfferSortOption.PriceAsc => query.OrderBy(x => x.DiscountedPrice),
                OfferSortOption.PriceDesc => query.OrderByDescending(x => x.DiscountedPrice),
                OfferSortOption.EndingSoon => query.OrderBy(x => x.EndDate),
                _ => query.OrderByDescending(x => x.CreatedAt)
            };

            var items = await query
                .Skip((searchParams.PageNumber - 1) * searchParams.PageSize)
                .Take(searchParams.PageSize)
                .ToListAsync(ct);

            return new PaginatedList<Offer>(items, totalCount, searchParams.PageNumber, searchParams.PageSize);
        }

        public async Task SoftDeleteAsync(int offerId, CancellationToken ct)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(ct);
            try
            {
                await _context.Offers
                    .Where(o => o.OfferId == offerId)
                    .ExecuteUpdateAsync(s => s.SetProperty(o => EF.Property<bool>(o, "IsDeleted"), true), ct);

                await _context.OfferInventories
                    .Where(i => i.OfferId == offerId)
                    .ExecuteUpdateAsync(s => s.SetProperty(i => EF.Property<bool>(i, "IsDeleted"), true), ct);

                await transaction.CommitAsync(ct);
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }

        public async Task EndEarlyAsync(int offerId, CancellationToken ct)
        {
            await _context.Offers
                .Where(o => o.OfferId == offerId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(o => o.EndDate, DateTime.UtcNow)
                    .SetProperty(o => o.Status, OfferStatus.Expired), ct);
        }
    }
}
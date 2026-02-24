using Application.Common.Dtos;
using Application.Common.Models;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Enums;
using Domain.Specifications.Coupons;
using Mapster;
using MediatR;

namespace Application.Features.Coupons.Queries.GetMyCoupons
{
    public class GetMyCouponsHandler : IRequestHandler<GetMyCouponsQuery, MyCouponsDto>
    {
        private readonly ICouponRepository _couponRepository;
        private readonly IParallelTaskRunner _parallelRunner;

        public GetMyCouponsHandler(ICouponRepository couponRepository, IParallelTaskRunner parallelRunner)
        {
            _couponRepository = couponRepository;
            _parallelRunner = parallelRunner;
        }

        public async Task<MyCouponsDto> Handle(GetMyCouponsQuery request, CancellationToken ct)
        {
            // Kick off ONE parallel task to get all counts via GROUP BY
            var countsTask = _parallelRunner.RunAsync<ICouponRepository, Dictionary<CouponStatus, int>>(
                repo => repo.GetCouponCountsByStatusAsync(request.CustomerId, ct), ct);

            // Run the main paginated query concurrently
            int skip = (request.PageNumber - 1) * request.PageSize;
            var listSpec = new MyCouponsPaginatedSpec(request.CustomerId, request.Tab, skip, request.PageSize);

            var coupons = await _couponRepository.ListAsync(listSpec, ct);

            // Wait for the counts to finish
            var groupedCounts = await countsTask;

            // Safely extract counts (defaults to 0 if the group didn't exist in SQL)
            int activeCount = groupedCounts.GetValueOrDefault(CouponStatus.Active, 0);
            int usedCount = groupedCounts.GetValueOrDefault(CouponStatus.Redeemed, 0);
            int expiredCount = groupedCounts.GetValueOrDefault(CouponStatus.Expired, 0);

            int currentTabTotal = request.Tab switch
            {
                CouponStatus.Redeemed => usedCount,
                CouponStatus.Expired => expiredCount,
                _ => activeCount
            };

            // Map and return
            var dtos = coupons.Adapt<List<CouponListItemDto>>();
            var paginatedList = new PaginatedList<CouponListItemDto>(dtos, currentTabTotal, request.PageNumber, request.PageSize);

            return new MyCouponsDto
            {
                ActiveCount = activeCount,
                UsedCount = usedCount,
                ExpiredCount = expiredCount,
                CurrentTab = request.Tab,
                Coupons = paginatedList
            };
        }
    }
}
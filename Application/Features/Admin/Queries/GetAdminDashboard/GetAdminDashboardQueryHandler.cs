using Application.Common.Dtos;
using Application.Common.Models;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Specifications.Offers;
using Mapster;
using MediatR;

namespace Application.Features.Admin.Queries.GetAdminDashboard
{
    public class GetAdminDashboardQueryHandler : IRequestHandler<GetAdminDashboardQuery, AdminDashboardDto>
    {
        private readonly IOfferRepository _offerRepository;
        private readonly IParallelTaskRunner _parallelRunner;
        public GetAdminDashboardQueryHandler(IOfferRepository offerRepository, IParallelTaskRunner parallelRunner)
        {
            _offerRepository = offerRepository;
            _parallelRunner = parallelRunner;
        }

        public async Task<AdminDashboardDto> Handle(GetAdminDashboardQuery request, CancellationToken ct)
        {
            var offerCountsTask = _parallelRunner.RunAsync<IOfferRepository, OfferCounts>(
              repo => repo.GetCountByStatusAsync(new GetAllOffersSpec(), ct), ct);

            var userStatsTask = _parallelRunner.RunAsync<IUserRepository, UserStatisticsDto>(
              repo => repo.GetUserStatisticsAsync(ct), ct);

            var recentOffers = await _offerRepository.ListAsync(new GetRecentOffersSpec(5), ct);

            await Task.WhenAll(offerCountsTask, userStatsTask);

            var dto = new AdminDashboardDto
            {
                RecentOffers = recentOffers.Adapt<List<RecentOfferBriefDto>>()
            };

            (await offerCountsTask).Adapt(dto);

            (await userStatsTask).Adapt(dto);

            return dto;
        }
    }
}

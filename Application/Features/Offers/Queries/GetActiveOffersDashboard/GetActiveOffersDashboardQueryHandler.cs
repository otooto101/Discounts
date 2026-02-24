using Application.Common.Dtos;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Specifications.Offers;
using Mapster;
using MediatR;

namespace Application.Features.Offers.Queries.GetActiveOffersDashboard
{
    public class GetActiveOffersDashboardQueryHandler : IRequestHandler<GetActiveOffersDashboardQuery, ActiveOffersDashboardDto>
    {
        private readonly IParallelTaskRunner _parallelRunner;

        public GetActiveOffersDashboardQueryHandler(IParallelTaskRunner parallelRunner)
        {
            _parallelRunner = parallelRunner;
        }

        public async Task<ActiveOffersDashboardDto> Handle(GetActiveOffersDashboardQuery request, CancellationToken ct)
        {
            var categoriesTask = _parallelRunner.RunAsync<ICategoryRepository, IReadOnlyList<Category>>(
                repo => repo.ListAsync(c => true, ct), ct);

            var offersTask = _parallelRunner.RunAsync<IOfferRepository, IReadOnlyList<Offer>>(
                repo => repo.ListAsync(new ActiveOffersForDashboardSpecification(request.CategoryName), ct), ct);

            await Task.WhenAll(categoriesTask, offersTask);

            var categories = await categoriesTask;
            var offers = await offersTask;

            return new ActiveOffersDashboardDto(
                categories.Adapt<List<CategoryDto>>(),
                offers.Adapt<List<CustomerOfferCardDto>>()
            );
        }
    }
}

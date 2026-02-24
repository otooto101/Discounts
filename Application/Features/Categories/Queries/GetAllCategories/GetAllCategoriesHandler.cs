using Application.Interfaces.Repositories;
using Domain.Specifications.Categories;
using MediatR;
using Mapster;
using Application.Common.Dtos;

namespace Application.Features.Categories.Queries.GetAllCategories
{
    public class GetAllCategoriesHandler : IRequestHandler<GetAllCategoriesQuery, List<CategoryDto>>
    {
        private readonly ICategoryRepository _repository;

        public GetAllCategoriesHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CategoryDto>> Handle(GetAllCategoriesQuery request, CancellationToken ct)
        {
            var spec = new GetAllCategoriesSpec();

            var categories = await _repository.ListAsync(spec, ct);

            return categories.Adapt<List<CategoryDto>>();
        }
    }
}

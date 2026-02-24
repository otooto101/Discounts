using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, int>
    {
        private readonly ICategoryRepository _repository;
        private readonly IDiscountsUnitOfWork _unitOfWork;

        public CreateCategoryCommandHandler(ICategoryRepository repository, IDiscountsUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(CreateCategoryCommand request, CancellationToken ct)
        {
            var category = new Category(request.Name);
            await _repository.AddAsync(category, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return category.CategoryId;
        }
    }
}

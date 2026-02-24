using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;

namespace Application.Features.Categories.Commands.UpdateCategory
{
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand>
    {
        private readonly ICategoryRepository _repository;
        private readonly IDiscountsUnitOfWork _unitOfWork;

        public UpdateCategoryCommandHandler(ICategoryRepository repository, IDiscountsUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateCategoryCommand request, CancellationToken ct)
        {
            var category = await _repository.GetByIdAsync(request.CategoryId, ct);

            if (category == null)
                throw new NotFoundException(string.Format(DomainErrors.Shared.NotFound, nameof(Category)));

            category.UpdateName(request.Name);

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}

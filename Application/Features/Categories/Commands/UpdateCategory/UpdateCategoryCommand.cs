using MediatR;

namespace Application.Features.Categories.Commands.UpdateCategory
{
    public record UpdateCategoryCommand(int CategoryId, string Name) : IRequest;
}

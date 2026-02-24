using FluentValidation;

namespace Application.Features.Admin.Queries.GetOffers
{
    public class GetAdminOffersQueryValidator : AbstractValidator<GetAdminOffersQuery>
    {
        public GetAdminOffersQueryValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1)
                .WithMessage("Page number must be at least 1.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("Page size must be between 1 and 100.");

            RuleFor(x => x.SearchTerm)
                .MaximumLength(100)
                .WithMessage("Search term is too long.");

            RuleFor(x => x.Status)
                .IsInEnum()
                .When(x => x.Status.HasValue)
                .WithMessage("Invalid status selected.");
        }
    }
}

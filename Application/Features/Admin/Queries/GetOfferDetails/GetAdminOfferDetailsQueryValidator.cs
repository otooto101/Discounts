using FluentValidation;

namespace Application.Features.Admin.Queries.GetOfferDetails
{
    public class GetAdminOfferDetailsQueryValidator : AbstractValidator<GetAdminOfferDetailsQuery>
    {
        public GetAdminOfferDetailsQueryValidator()
        {
            RuleFor(x => x.OfferId)
                .NotEmpty().WithMessage("Offer ID is required.")
                .GreaterThan(0).WithMessage("Invalid Offer ID format.");
        }
    }
}

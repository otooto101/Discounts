using FluentValidation;

namespace Application.Features.Offers.Queries.GetOfferDetails
{
    public class GetOfferDetailsQueryValidator : AbstractValidator<GetOfferDetailsQuery>
    {
        public GetOfferDetailsQueryValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .GreaterThan(0);
        }
    }
}
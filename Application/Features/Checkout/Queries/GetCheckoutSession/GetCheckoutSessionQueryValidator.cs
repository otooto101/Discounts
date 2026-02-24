using FluentValidation;

namespace Application.Features.Checkout.Queries.GetCheckoutSession
{
    public class GetCheckoutSessionQueryValidator : AbstractValidator<GetCheckoutSessionQuery>
    {
        public GetCheckoutSessionQueryValidator()
        {
            RuleFor(x => x.OfferId)
                .NotEmpty()
                .GreaterThan(0);

            RuleFor(x => x.CustomerId)
                .NotEmpty()
                .GreaterThan(0);
        }
    }
}

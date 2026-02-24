using FluentValidation;

namespace Application.Features.Coupons.Queries.GetMyCoupons
{
    public class GetMyCouponsQueryValidator : AbstractValidator<GetMyCouponsQuery>
    {
        public GetMyCouponsQueryValidator()
        {
            RuleFor(x => x.CustomerId)
                .NotEmpty()
                .GreaterThan(0);

            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1);

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 50);

            RuleFor(x => x.Tab)
                .IsInEnum();
        }
    }
}
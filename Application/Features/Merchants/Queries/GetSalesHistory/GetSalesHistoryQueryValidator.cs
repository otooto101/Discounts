using Domain.Constants;
using FluentValidation;

namespace Application.Features.Merchants.Queries.GetSalesHistory
{
    public class GetSalesHistoryQueryValidator : AbstractValidator<GetSalesHistoryQuery>
    {
        public GetSalesHistoryQueryValidator()
        {
            RuleFor(x => x.MerchantId)
                .NotEmpty()
                .GreaterThan(0);

            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1);

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100);

            RuleFor(x => x.CouponCode)
                .MaximumLength(20)
                .When(x => !string.IsNullOrEmpty(x.CouponCode));

            RuleFor(x => x.EndDate)
                .GreaterThanOrEqualTo(x => x.StartDate!.Value)
                .WithMessage(DomainErrors.Offer.InvalidDateRange)
                .When(x => x.StartDate.HasValue && x.EndDate.HasValue);

            RuleFor(x => x.StartDate)
                .LessThanOrEqualTo(DateTime.UtcNow)
                .WithMessage(DomainErrors.Shared.StartDateInFuture)
                .When(x => x.StartDate.HasValue);
        }
    }
}
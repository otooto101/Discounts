using Domain.Constants;
using FluentValidation;

namespace Application.Features.Offers.Commands.PurchaseOffer
{
    public class PurchaseOfferCommandValidator : AbstractValidator<PurchaseOfferCommand>
    {
        public PurchaseOfferCommandValidator()
        {
            // Use CascadeMode.Stop to prevent logic checks from running if format fails
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.OfferId).GreaterThan(0).WithMessage(DomainErrors.Coupon.InvalidOfferId);
            RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage(DomainErrors.Coupon.InvalidCustomerId);
            RuleFor(x => x.CardName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.CardNumber).NotEmpty().Matches(@"^\d{13,19}$");

            RuleFor(x => x.ExpiryDate)
                .NotEmpty()
                .Matches(@"^(0[1-9]|1[0-2])\/?([0-9]{2})$")
                .Must(BeAFutureDate)
                .WithMessage(DomainErrors.Payment.CardExpired);

            RuleFor(x => x.Cvc).NotEmpty().Matches(@"^\d{3,4}$");
        }

        private bool BeAFutureDate(string expiry)
        {
            if (string.IsNullOrWhiteSpace(expiry)) return false;

            var parts = expiry.Split('/');
            if (parts.Length != 2) return false;

            if (int.TryParse(parts[0], out int month) && int.TryParse(parts[1], out int year))
            {
                if (month < 1 || month > 12) return false;

                var expiryDate = new DateTime(2000 + year, month, 1).AddMonths(1).AddDays(-1);
                return expiryDate >= DateTime.Today;
            }

            return false;
        }
    }
}
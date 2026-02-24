using FluentValidation;
using Web.Models;

namespace Web.Validators
{
    public class PaymentViewModelValidator : AbstractValidator<PaymentViewModel>
    {
        public PaymentViewModelValidator()
        {
            RuleFor(x => x.CardName)
                .NotEmpty().WithMessage("Name on card is required.")
                .MaximumLength(50).WithMessage("Name is too long.");


            RuleFor(x => x.CardNumber)
                .NotEmpty().WithMessage("Card number is required.")
                .Matches(@"^(\d{4}[ \-]?){3}\d{4}$").WithMessage("Card number must be exactly 16 digits.");

            RuleFor(x => x.ExpiryDate)
                .NotEmpty().WithMessage("Expiry date is required.")
                .Matches(@"^(0[1-9]|1[0-2])\/?([0-9]{2})$").WithMessage("Expiry must be in MM/YY format.");

            RuleFor(x => x.Cvc)
                .NotEmpty().WithMessage("CVC is required.")
                .Matches(@"^\d{3}$").WithMessage("CVC must be exactly 3 digits.");
        }
    }
}

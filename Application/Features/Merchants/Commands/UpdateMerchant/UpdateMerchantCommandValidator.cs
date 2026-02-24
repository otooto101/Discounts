using FluentValidation;
using Domain.Constants;

namespace Application.Features.Merchants.Commands.UpdateMerchant
{
    public class UpdateMerchantCommandValidator : AbstractValidator<UpdateMerchantCommand>
    {
        public UpdateMerchantCommandValidator()
        {
            RuleFor(x => x.MerchantId)
                .NotEmpty()
                .GreaterThan(0);

            RuleFor(x => x.CompanyName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.ContactEmail)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.NewPassword)
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$")
                .WithMessage(DomainErrors.Shared.PasswordComplexity)
                .When(x => !string.IsNullOrWhiteSpace(x.NewPassword));
        }
    }
}
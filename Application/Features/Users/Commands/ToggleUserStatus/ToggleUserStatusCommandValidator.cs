using Domain.Constants;
using FluentValidation;

namespace Application.Features.Users.Commands.ToggleUserStatus
{
    public class ToggleUserStatusCommandValidator : AbstractValidator<ToggleUserStatusCommand>
    {
        public ToggleUserStatusCommandValidator()
        {
            RuleFor(x => x.IdentityId)
                .NotEmpty().WithMessage(DomainErrors.Merchant.IdentityRequired)
                .MinimumLength(5);
        }
    }
}
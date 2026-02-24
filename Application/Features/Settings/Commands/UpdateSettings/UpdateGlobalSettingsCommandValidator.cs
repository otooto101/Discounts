using Domain.Constants;
using FluentValidation;

namespace Application.Features.Settings.Commands.UpdateSettings
{
    public class UpdateGlobalSettingsCommandValidator : AbstractValidator<UpdateGlobalSettingsCommand>
    {
        public UpdateGlobalSettingsCommandValidator()
        {
            RuleFor(x => x.BookingDurationMinutes)
                .InclusiveBetween(5, 1440)
                .WithMessage(DomainErrors.GlobalSetting.BookingDurationRange);

            RuleFor(x => x.MerchantEditPeriodHours)
                .InclusiveBetween(0, 168)
                .WithMessage(DomainErrors.GlobalSetting.MerchantPeriodRange);
        }
    }
}
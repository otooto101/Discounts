using MediatR;

namespace Application.Features.Settings.Commands.UpdateSettings
{
    public record UpdateGlobalSettingsCommand(
            int BookingDurationMinutes,
            int MerchantEditPeriodHours,
            bool IsReservationCleanupActive,
            bool IsOfferExpirationActive
        ) : IRequest;
}

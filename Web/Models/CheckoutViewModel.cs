using Application.Common.Dtos;

namespace Web.Models
{
    public class CheckoutViewModel
    {
        public OfferDetailsDto Offer { get; set; } = null!;
        public bool HasActiveReservation { get; set; }
        public int ReservationSecondsLeft { get; set; }
    }
}

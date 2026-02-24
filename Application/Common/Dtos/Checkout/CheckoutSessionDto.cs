namespace Application.Common.Dtos
{
    public class CheckoutSessionDto
    {
        public OfferDetailsDto Offer { get; set; } = null!;
        public bool HasActiveReservation { get; set; }
        public int ReservationSecondsLeft { get; set; }
    }
}

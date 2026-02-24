using Api.Attributes;
using Api.Extensions;
using Api.Models.Requests;
using Application.Features.Offers.Commands.PurchaseOffer;
using Application.Features.Offers.Commands.ReserveOffer;
using Asp.Versioning;
using Domain.Enums;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace Api.Controllers.V1.Customer
{
    [ApiVersion("1.0")]
    [Authorize(Roles = nameof(UserRole.Customer))]
    [Route("api/v{version:apiVersion}/checkout")]
    [Produces(MediaTypeNames.Application.Json)]
    public class CheckoutController : BaseApiController
    {
        #region Reserve Documentation
        /// <summary>
        /// Places a temporary hold/reservation on an offer.
        /// </summary>
        /// <remarks>
        /// Use this before initiating a purchase to ensure stock is held for the customer. 
        /// Reservations are typically held for a short period (e.g., 10 minutes) and managed by a background cleanup job.
        /// </remarks>
        /// <param name="offerId">The hashed ID of the offer to reserve.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Confirmation of the reservation.</returns>
        [HttpPost("reserve/{offerId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        #endregion
        public async Task<IActionResult> Reserve([FromHashId] int offerId, CancellationToken ct)
        {
            var command = new ReserveOfferCommand(offerId, User.GetCustomerId());
            var hashedOfferId = await Mediator.Send(command, ct);

            return Ok(new { HashedOfferId = hashedOfferId, Message = "Offer reserved!" });
        }

        #region Purchase Documentation
        /// <summary>
        /// Completes the purchase of a reserved offer and generates a coupon.
        /// </summary>
        /// <remarks>
        /// This endpoint processes the payment details and permanently deducts the stock.
        /// Ensure a valid reservation exists before calling this to prevent race conditions.
        /// </remarks>
        /// <param name="offerId">The hashed ID of the offer being purchased.</param>
        /// <param name="request">The payment and card details.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A successful purchase message and the Hashed Coupon ID.</returns>
        [HttpPost("purchase/{offerId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        #endregion
        public async Task<IActionResult> Purchase(
            [FromHashId] int offerId,
            [FromBody] PurchaseOfferRequest request,
            CancellationToken ct)
        {
            var command = request.Adapt<PurchaseOfferCommand>() with
            {
                OfferId = offerId,
                CustomerId = User.GetCustomerId()
            };

            var hashedCouponId = await Mediator.Send(command, ct);

            return Ok(new
            {
                CouponId = hashedCouponId,
                Message = "Payment successful! Your coupon is ready."
            });
        }
    }
}
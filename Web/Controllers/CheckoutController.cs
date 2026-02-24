using Application.Features.Checkout.Queries.GetCheckoutSession;
using Application.Features.Offers.Commands.PurchaseOffer;
using Application.Features.Offers.Commands.ReserveOffer;
using Domain.Enums;
using FormHelper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Extensions;
using Web.Models;

namespace Web.Controllers
{
    [Authorize(Roles = nameof(UserRole.Customer))]
    [Route("customer")]
    public class CheckoutController : Controller
    {
        private readonly IMediator _mediator;

        public CheckoutController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("booking/{offerId}")]
        [ValidateAntiForgeryToken]
        [AllowAnonymous]
        public async Task<IActionResult> Reserve([FromHashId] int offerId, CancellationToken ct)
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated)
                return FormResult.CreateWarningResult("You must be logged in to reserve an offer.");

            if (!User.IsInRole(nameof(UserRole.Customer)))
                return FormResult.CreateErrorResult("Only customer accounts can reserve offers.");

            int customerId = User.GetCustomerId();

            var command = new ReserveOfferCommand(offerId, customerId);
            string hashedOfferId = await _mediator.Send(command, ct);

            return FormResult.CreateSuccessResult(
                "Offer reserved!",
                Url.Action(nameof(Checkout), new { offerId = hashedOfferId })
            );
        }

        [HttpGet("checkout/{offerId}")]
        public async Task<IActionResult> Checkout([FromHashId] int offerId, CancellationToken ct)
        {
            int customerId = User.GetCustomerId();

            var query = new GetCheckoutSessionQuery(offerId, customerId);
            var sessionData = await _mediator.Send(query, ct);

            if (!sessionData.HasActiveReservation)
            {
                TempData["ErrorMessage"] = "Your reservation has expired.";

                return this.RedirectToAction<OfferController>(
                    nameof(OfferController.Details),
                    new { id = sessionData.Offer.OfferId }
                );
            }

            return View(sessionData);
        }

        [HttpPost("purchase/{offerId}")]
        [ValidateAntiForgeryToken]
        [FormValidator]
        public async Task<IActionResult> Purchase([FromHashId] int offerId, PaymentViewModel model, CancellationToken ct)
        {
            int customerId = User.GetCustomerId();

            var command = new PurchaseOfferCommand(
                offerId,
                customerId,
                model.CardName,
                model.CardNumber,
                model.ExpiryDate,
                model.Cvc
            );

            string hashedCouponId = await _mediator.Send(command, ct);

            return this.FormSuccess<MyCouponsController>(
                "Payment successful! Your coupon has been generated.",
                nameof(MyCouponsController.Details),
                new { id = hashedCouponId }
            );
        }
    }
}
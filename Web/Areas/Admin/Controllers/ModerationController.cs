using Application.Common.Models;
using Application.Features.Admin.Commands.ApproveOffer;
using Application.Features.Admin.Commands.RejectOffer;
using Application.Features.Admin.Queries.GetOfferDetails;
using Application.Features.Admin.Queries.GetOffers;
using Domain.Enums;
using FormHelper;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Areas.Admin.Models;
using Web.Extensions;

namespace Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public class ModerationController(ISender sender) : Controller
    {
        private readonly ISender _sender = sender;

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] GetAdminOffersQuery query, CancellationToken ct)
        {
            var result = await _sender.Send(query, ct);

            return View(new ModerationIndexViewModel
            {
                Offers = result.Adapt<PaginatedList<AdminOfferListItemViewModel>>(),
                Filters = query
            });
        }

        [HttpGet("details/{id}")]
        public async Task<IActionResult> Details([FromHashId] int id, CancellationToken ct)
        {
            var query = new GetAdminOfferDetailsQuery(id);

            var dto = await _sender.Send(query, ct);
            var viewModel = dto.Adapt<AdminOfferDetailsViewModel>();

            return View(viewModel);
        }

        [HttpPost("approve/{offerId}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve([FromHashId] int offerId, CancellationToken ct)
        {
            var command = new ApproveOfferCommand(offerId);
            await _sender.Send(command, ct);

            TempData["SuccessMessage"] = "The offer has been approved and is now live for customers!";

            return FormResult.CreateSuccessResult("Offer approved!", Url.Action(nameof(Index)));
        }

        [HttpPost("reject/{offerId}")]
        [ValidateAntiForgeryToken]
        [FormValidator]
        public async Task<IActionResult> Reject([FromHashId] int offerId, RejectOfferInputModel rejectInput, CancellationToken ct)
        {
            var command = new RejectOfferCommand(offerId, rejectInput.Reason);
            await _sender.Send(command, ct);

            return FormResult.CreateSuccessResult(
                "The offer has been rejected. The merchant will see your notes.",
                Url.Action(nameof(Index))
            );
        }
    }
}

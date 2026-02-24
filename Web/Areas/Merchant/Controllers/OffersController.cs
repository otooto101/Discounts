using Application.Features.Offers.Commands.DeleteOffer;
using Application.Features.Offers.Commands.EndOfferEarly;
using Application.Features.Merchants.Queries.GetMerchantOfferDetails;
using Application.Features.Merchants.Queries.GetMerchantOffers;
using Application.Features.Offers.Commands.CreateOffer;
using Application.Interfaces;
using Domain.Constants;
using Domain.Enums;
using FormHelper;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Areas.Merchant.Models;
using Web.Extensions;
using Web.Filters;
using Application.Features.Offers.Commands.UpdateOffer;

namespace Web.Areas.Merchant.Controllers
{
    [Area("Merchant")]
    [Authorize(Roles = nameof(UserRole.Merchant))]
    [Route("merchant/offers")]
    public class OffersController : Controller
    {
        private readonly ISender _sender;
        private readonly IFileStorageService _fileService;

        public OffersController(ISender sender, IFileStorageService fileService)
        {
            _sender = sender;
            _fileService = fileService;
        }

        [HttpGet("details/{id}")]
        public async Task<IActionResult> Details([FromHashId] int id, CancellationToken ct)
        {
            var query = new GetMerchantOfferDetailsQuery(id, User.GetMerchantId());
            var offerDetails = await _sender.Send(query, ct);
            return View(offerDetails);
        }

        [HttpGet("edit/{id}")]
        [PopulateCategories]
        public async Task<IActionResult> Edit([FromHashId] int id, CancellationToken ct)
        {
            var query = new GetMerchantOfferDetailsQuery(id, User.GetMerchantId());
            var details = await _sender.Send(query, ct);
            return View(details.Adapt<EditOfferViewModel>());
        }

        [HttpPost("edit/{id}")]
        [ValidateAntiForgeryToken]
        [FormValidator]
        public async Task<IActionResult> Edit([FromHashId] int id, EditOfferViewModel model, CancellationToken ct)
        {
            var updatedFileName = await _fileService.ProcessFileReplacementAsync(
                model.NewImage, model.ExistingImageFile, StorageFolders.Offers, ct);

            var command = model.Adapt<UpdateOfferCommand>() with
            {
                OfferId = id,
                MerchantId = User.GetMerchantId(),
                ImageFileName = updatedFileName
            };

            await _sender.Send(command, ct);

            return FormResult.CreateSuccessResult(
                "Offer updated successfully!",
                Url.Action(nameof(Details), new { id = model.OfferId })
            );
        }

        [HttpPost("delete/{id}")]
        [ValidateAntiForgeryToken]
        [FormValidator]
        public async Task<IActionResult> Delete([FromHashId] int id, CancellationToken ct)
        {
            var command = new DeleteOfferCommand(id, User.GetMerchantId());
            await _sender.Send(command, ct);

            return FormResult.CreateSuccessResult(
                "Offer deleted successfully.",
                Url.Action(nameof(Index))
            );
        }

        [HttpPost("end-early/{id}")]
        [ValidateAntiForgeryToken]
        [FormValidator]
        public async Task<IActionResult> EndEarly([FromHashId] int id, CancellationToken ct)
        {
            var command = new EndOfferEarlyCommand(id, User.GetMerchantId());
            await _sender.Send(command, ct);

            return FormResult.CreateSuccessResult(
                "Offer has been successfully ended early.",
                Url.Action(nameof(Index))
            );
        }

        [HttpGet("create")]
        [PopulateCategories]
        public async Task<IActionResult> Create(CancellationToken ct) => View(new CreateOfferViewModel());

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        [FormValidator]
        public async Task<IActionResult> Create(CreateOfferViewModel model, CancellationToken ct)
        {
            var savedFileName = await _fileService.ProcessFileReplacementAsync(
                model.Image, null, "offers", ct);

            var command = model.Adapt<CreateOfferCommand>();
            command.MerchantId = User.GetMerchantId();
            command.ImageFileName = savedFileName;

            var encodedId = await _sender.Send(command, ct);

            return FormResult.CreateSuccessResult(
                "Offer created successfully and is now pending approval.",
                Url.Action(nameof(Details), new { id = encodedId })
            );
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] GetMerchantOffersQuery query, CancellationToken ct)
        {
            var secureQuery = query with { MerchantId = User.GetMerchantId() };
            var result = await _sender.Send(secureQuery, ct);

            return View(new MerchantOffersViewModel
            {
                Offers = result,
                Filters = query
            });
        }
    }
}
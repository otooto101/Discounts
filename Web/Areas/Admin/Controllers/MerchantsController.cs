using Application.Features.Merchants.Commands.CreateMerchant;
using Application.Features.Merchants.Commands.UpdateMerchant;
using Application.Features.Merchants.Queries.GetPagedMerchants;
using Domain.Enums;
using FormHelper;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Areas.Admin.Models;

namespace Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [Route("Admin/Merchants")]
    public class MerchantsController : Controller
    {
        private readonly ISender _sender;

        public MerchantsController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm, int pageNumber = 1, CancellationToken ct = default)
        {

            var query = new GetPagedMerchantsQuery(searchTerm, pageNumber, 10);
            var pagedData = await _sender.Send(query, ct);

            var viewModel = new MerchantsIndexViewModel
            {
                Merchants = pagedData,
                SearchTerm = searchTerm
            };

            return View(viewModel);
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        [FormValidator]
        public async Task<IActionResult> Create(CreateMerchantInputModel model, CancellationToken ct)
        {
            var command = model.Adapt<CreateMerchantCommand>();

            await _sender.Send(command, ct);

            return FormResult.CreateSuccessResult(
                "Merchant account created successfully!",
                Url.Action(nameof(Index))
            );
        }
        [HttpPost("update")]
        [ValidateAntiForgeryToken]
        [FormValidator]
        public async Task<IActionResult> Update(UpdateMerchantInputModel model, CancellationToken ct)
        {
            var command = model.Adapt<UpdateMerchantCommand>();

            await _sender.Send(command, ct);

            return FormResult.CreateSuccessResult(
                "Merchant profile updated successfully!",
                Url.Action(nameof(Index))
            );
        }
    }
}
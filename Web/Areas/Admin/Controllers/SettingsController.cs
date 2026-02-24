using Application.Features.Settings.Commands.UpdateSettings;
using Application.Features.Settings.Queries.GetSettings;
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
    [Route("Admin/Settings")]
    public class SettingsController(ISender sender) : Controller
    {
        private readonly ISender _sender = sender;

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var query = new GetGlobalSettingsQuery();
            var dto = await _sender.Send(query, ct);

            var model = dto.Adapt<SystemSettingsViewModel>();

            return View(model);
        }

        [HttpPost("Update")]
        [ValidateAntiForgeryToken]
        [FormValidator]
        public async Task<IActionResult> Update(SystemSettingsViewModel model, CancellationToken ct)
        {
            var command = model.Adapt<UpdateGlobalSettingsCommand>();

            await _sender.Send(command, ct);

            return FormResult.CreateSuccessResult(
                "Global settings have been updated and synchronized to cache.",
                Url.Action(nameof(Index))
            );
        }
    }
}

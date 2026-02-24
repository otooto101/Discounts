using Application.Features.Users.Commands.ToggleUserStatus;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [Route("admin/users")]
    public class UsersController(ISender sender) : Controller
    {
        private readonly ISender _sender = sender;

        [HttpPost("toggle-status/{identityId}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(string identityId, CancellationToken ct)
        {
            await _sender.Send(new ToggleUserStatusCommand(identityId), ct);

            return Json(new { success = true, message = "User status updated successfully." });
        }
    }
}

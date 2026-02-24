using Application.Features.Users.Commands.ToggleUserStatus;
using Asp.Versioning;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace Api.Controllers.V1.Admin
{
    [ApiVersion("1.0")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [Route("api/v{version:apiVersion}/users")]
    [Produces(MediaTypeNames.Application.Json)]
    public class UsersController : BaseApiController
    {
        #region ToggleStatus Documentation
        /// <summary>
        /// Globally blocks or unblocks any user account by its Identity ID.
        /// </summary>
        /// <remarks>
        /// This is a security-critical endpoint used to revoke access for malicious users 
        /// or reinstate accounts after review. It affects the underlying Identity user's 
        /// ability to authenticate.
        /// </remarks>
        /// <param name="identityId">The GUID string representing the Identity User.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A message confirming the status change.</returns>
        [HttpPost("{identityId}/toggle-status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        #endregion
        public async Task<IActionResult> ToggleStatus(string identityId, CancellationToken ct)
        {
            await Mediator.Send(new ToggleUserStatusCommand(identityId), ct);

            return Ok(new { Message = "User access status has been updated." });
        }
    }
}
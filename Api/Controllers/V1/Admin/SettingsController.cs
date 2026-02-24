using Application.Common.Dtos;
using Application.Features.Settings.Commands.UpdateSettings;
using Application.Features.Settings.Queries.GetSettings;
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
    [Route("api/v{version:apiVersion}/settings")]
    [Produces(MediaTypeNames.Application.Json)]
    public class SettingsController : BaseApiController
    {
        #region GetSettings Documentation
        /// <summary>
        /// Retrieves the current global system configurations.
        /// </summary>
        /// <remarks>
        /// Includes critical values like booking durations and the status of background cleanup jobs.
        /// </remarks>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A DTO containing global system settings.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(GlobalSettingsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        #endregion
        public async Task<IActionResult> GetSettings(CancellationToken ct)
        {
            var result = await Mediator.Send(new GetGlobalSettingsQuery(), ct);
            return Ok(result);
        }

        #region UpdateSettings Documentation
        /// <summary>
        /// Updates global system parameters and toggles background job states.
        /// </summary>
        /// <remarks>
        /// Changes here take immediate effect on the logic for offer reservations and background expiration sweeps.
        /// 
        /// Sample request:
        /// 
        ///     PUT /api/v1/settings
        ///     {
        ///        "bookingDurationMinutes": 15,
        ///        "merchantEditPeriodHours": 24,
        ///        "isReservationCleanupActive": true,
        ///        "isOfferExpirationActive": true
        ///     }
        /// 
        /// </remarks>
        /// <param name="command">The updated global settings command.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A success message.</returns>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        #endregion
        public async Task<IActionResult> UpdateSettings([FromBody] UpdateGlobalSettingsCommand command, CancellationToken ct)
        {
            await Mediator.Send(command, ct);
            return Ok(new { Message = "Global settings have been updated successfully." });
        }
    }
}
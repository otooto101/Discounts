using Api.Attributes;
using Api.Models.Requests;
using Application.Common.Dtos;
using Application.Common.Models;
using Application.Features.Admin.Commands.ApproveOffer;
using Application.Features.Admin.Commands.RejectOffer;
using Application.Features.Admin.Queries.GetOfferDetails;
using Application.Features.Admin.Queries.GetOffers;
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
    [Route("api/v{version:apiVersion}/moderation")]
    [Produces(MediaTypeNames.Application.Json)]
    public class ModerationController : BaseApiController
    {
        #region GetOffers Documentation
        /// <summary>
        /// Retrieves a paginated list of offers for moderation review.
        /// </summary>
        /// <remarks>
        /// This endpoint allows administrators to filter offers by status (Pending, Active, Rejected) to manage the moderation queue.
        /// </remarks>
        /// <param name="query">Filter parameters including status and search term.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A paginated list of offers with summary info.</returns>
        [HttpGet("offers")]
        [ProducesResponseType(typeof(PaginatedList<AdminOfferListItemDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        #endregion
        public async Task<IActionResult> GetOffers([FromQuery] GetAdminOffersQuery query, CancellationToken ct)
        {
            var result = await Mediator.Send(query, ct);
            return Ok(result);
        }

        #region GetDetails Documentation
        /// <summary>
        /// Retrieves full details of a specific offer for deep review.
        /// </summary>
        /// <remarks>
        /// Includes merchant contact info and full description to help the admin decide whether to approve or reject.
        /// </remarks>
        /// <param name="id">The hashed ID of the offer.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Full offer details for moderation purposes.</returns>
        [HttpGet("offers/{id}")]
        [ProducesResponseType(typeof(AdminOfferDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        #endregion
        public async Task<IActionResult> GetDetails([FromHashId] int id, CancellationToken ct)
        {
            var result = await Mediator.Send(new GetAdminOfferDetailsQuery(id), ct);
            return Ok(result);
        }

        #region Approve Documentation
        /// <summary>
        /// Approves an offer, moving it from 'Pending' to 'Active'.
        /// </summary>
        /// <remarks>
        /// Once approved, the offer becomes visible to all customers in the public browse section.
        /// </remarks>
        /// <param name="offerId">The hashed ID of the offer to approve.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A success message.</returns>
        [HttpPost("approve/{offerId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        #endregion
        public async Task<IActionResult> Approve([FromHashId] int offerId, CancellationToken ct)
        {
            await Mediator.Send(new ApproveOfferCommand(offerId), ct);
            return Ok(new { Message = "Offer approved successfully." });
        }

        #region Reject Documentation
        /// <summary>
        /// Rejects an offer and provides a feedback reason to the merchant.
        /// </summary>
        /// <remarks>
        /// The rejection reason is stored and can be viewed by the merchant to help them correct and resubmit the offer.
        /// </remarks>
        /// <param name="offerId">The hashed ID of the offer to reject.</param>
        /// <param name="request">The rejection reason payload.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A success message.</returns>
        [HttpPost("reject/{offerId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        #endregion
        public async Task<IActionResult> Reject(
            [FromHashId] int offerId,
            [FromBody] RejectOfferRequest request,
            CancellationToken ct)
        {
            await Mediator.Send(new RejectOfferCommand(offerId, request.Reason), ct);
            return Ok(new { Message = "Offer rejected successfully." });
        }
    }
}
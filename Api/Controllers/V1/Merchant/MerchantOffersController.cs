using Api.Attributes;
using Api.Extensions;
using Api.Models.Requests;
using Application.Common.Dtos;
using Application.Common.Models;
using Application.Features.Merchants.Queries.GetMerchantOfferDetails;
using Application.Features.Offers.Commands.CreateOffer;
using Application.Features.Offers.Commands.DeleteOffer;
using Application.Features.Offers.Commands.EndOfferEarly;
using Application.Features.Offers.Commands.UpdateOffer;
using Asp.Versioning;
using Domain.Enums;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace Api.Controllers.V1.Merchant
{
    [ApiVersion("1.0")]
    [Authorize(Roles = nameof(UserRole.Merchant))]
    [Route("api/v{version:apiVersion}/merchant/offers")]
    [Produces(MediaTypeNames.Application.Json)]
    public class MerchantOffersController : BaseApiController
    {
        #region GetPaged Documentation
        /// <summary>
        /// Retrieves a paginated list of offers belonging to the logged-in merchant.
        /// </summary>
        /// <remarks>
        /// Use this endpoint to populate the merchant dashboard. It automatically filters by the current user's MerchantId.
        /// </remarks>
        /// <param name="request">Search, Status, and Pagination parameters.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A paginated list of the merchant's offers.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(PaginatedList<MerchantOfferDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        #endregion
        public async Task<IActionResult> GetPaged([FromQuery] GetMerchantOffersRequest request, CancellationToken ct)
        {
            var secureQuery = request.ToQuery(User.GetMerchantId());
            var result = await Mediator.Send(secureQuery, ct);
            return Ok(result);
        }

        #region GetDetails Documentation
        /// <summary>
        /// Retrieves the full details of a specific merchant offer including sales statistics.
        /// </summary>
        /// <param name="offerId">The hashed ID of the offer.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Detailed metrics and info for the specified offer.</returns>
        [HttpGet("{offerId}")]
        [ProducesResponseType(typeof(MerchantOfferDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        #endregion
        public async Task<IActionResult> GetDetails([FromHashId] int offerId, CancellationToken ct)
        {
            var query = new GetMerchantOfferDetailsQuery(offerId, User.GetMerchantId());
            var result = await Mediator.Send(query, ct);
            return Ok(result);
        }

        #region Create Documentation
        /// <summary>
        /// Creates a new offer with a Base64 encoded image.
        /// </summary>
        /// <remarks>
        /// The 'imageBase64' should be a full data URI string. 
        /// Upon creation, the offer is set to 'Pending' status and must be approved by an administrator.
        /// </remarks>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        #endregion
        public async Task<IActionResult> Create([FromBody] CreateOfferRequest request, CancellationToken ct)
        {
            var command = request.Adapt<CreateOfferCommand>();
            command.MerchantId = User.GetMerchantId();

            var encodedId = await Mediator.Send(command, ct);
            return Ok(new { OfferId = encodedId, Message = "Offer submitted and is awaiting moderation." });
        }

        #region Update Documentation
        /// <summary>
        /// Updates an existing offer's details.
        /// </summary>
        /// <remarks>
        /// If 'newImageBase64' is provided, the system will replace the existing physical file in storage.
        /// </remarks>
        [HttpPut("{offerId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        #endregion
        public async Task<IActionResult> Update([FromHashId] int offerId, [FromBody] UpdateOfferApiRequest request, CancellationToken ct)
        {
            var command = request.Adapt<UpdateOfferCommand>() with
            {
                OfferId = offerId,
                MerchantId = User.GetMerchantId()
            };

            await Mediator.Send(command, ct);
            return NoContent();
        }

        #region Delete Documentation
        /// <summary>
        /// Deletes an offer and removes its associated physical image from the server.
        /// </summary>
        [HttpDelete("{offerId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        #endregion
        public async Task<IActionResult> Delete([FromHashId] int offerId, CancellationToken ct)
        {
            await Mediator.Send(new DeleteOfferCommand(offerId, User.GetMerchantId()), ct);
            return Ok(new { Message = "Offer deleted successfully." });
        }

        #region EndEarly Documentation
        /// <summary>
        /// Manually terminates an active offer before its scheduled end date.
        /// </summary>
        [HttpPost("{offerId}/end-early")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        #endregion
        public async Task<IActionResult> EndEarly([FromHashId] int offerId, CancellationToken ct)
        {
            await Mediator.Send(new EndOfferEarlyCommand(offerId, User.GetMerchantId()), ct);
            return Ok(new { Message = "Offer has been ended early." });
        }
    }
}
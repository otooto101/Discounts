using Api.Attributes;
using Api.Extensions;
using Api.Models.Requests;
using Application.Common.Dtos;
using Application.Common.Models;
using Application.Features.Offers.Queries.GetOfferDetails;
using Application.Features.Offers.Queries.GetPaginatedOffers;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace Api.Controllers.V1.Public
{
    [AllowAnonymous]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/offers")]
    [Produces(MediaTypeNames.Application.Json)]
    public class OffersController : BaseApiController
    {
        #region Browse Offers
        /// <summary>
        /// Browses all active, approved offers with filtering and pagination.
        /// </summary>
        /// <remarks>
        /// Sample request:
        /// 
        ///     GET /api/v1/offers?searchTerm=laptop&amp;categoryId=5&amp;minPrice=100&amp;maxPrice=1500&amp;pageNumber=1&amp;pageSize=12
        /// 
        /// </remarks>
        /// <param name="request">The query parameters for filtering and pagination.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A paginated list of active offers.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(PaginatedList<OfferDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Browse([FromQuery] GetOffersApiRequest request, CancellationToken ct)
        {
            var query = request.ToQuery();
            var result = await Mediator.Send(query, ct);

            return Ok(result);
        }
        #endregion

        #region Get Offer Details
        /// <summary>
        /// Gets specific details of a single offer by its hashed ID.
        /// </summary>
        /// <remarks>
        /// Sample request:
        /// 
        ///     GET /api/v1/offers/x7bV9kP2mQa
        /// 
        /// </remarks>
        /// <param name="offerId">The hashed ID of the offer.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Detailed information about the requested offer.</returns>
        [HttpGet("{offerId}")]
        [ProducesResponseType(typeof(OfferDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetDetails([FromHashId] int offerId, CancellationToken ct)
        {
            var result = await Mediator.Send(new GetOfferDetailsQuery(offerId), ct);

            return Ok(result);
        }
        #endregion
    }
}
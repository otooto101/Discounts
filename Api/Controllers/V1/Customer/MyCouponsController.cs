using Api.Attributes;
using Api.Extensions;
using Api.Models.Requests;
using Application.Common.Dtos;
using Application.Features.Coupons.Queries.GetCouponDetails;
using Asp.Versioning;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace Api.Controllers.V1.Customer
{
    [Authorize(Roles = nameof(UserRole.Customer))]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/my-coupons")]
    [Produces(MediaTypeNames.Application.Json)]
    public class MyCouponsController : BaseApiController
    {
        #region GetMyCoupons Documentation
        /// <summary>
        /// Retrieves the logged-in customer's coupon collection.
        /// </summary>
        /// <remarks>
        /// This endpoint provides a "tabbed" view of coupons (Active, Redeemed, Expired) 
        /// along with counts for each category to support UI badges.
        /// </remarks>
        /// <param name="request">The tab selection (CouponStatus) and pagination parameters.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A DTO containing paginated coupons and summary counts for all tabs.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(MyCouponsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        #endregion
        public async Task<IActionResult> GetMyCoupons([FromQuery] GetMyCouponsApiRequest request, CancellationToken ct)
        {
            var secureQuery = request.ToQuery(User.GetCustomerId());

            var result = await Mediator.Send(secureQuery, ct);

            return Ok(result);
        }

        #region GetDetails Documentation
        /// <summary>
        /// Retrieves the full details of a specific coupon, including the redemption code.
        /// </summary>
        /// <remarks>
        /// The 'couponId' must be the hashed version. The system validates ownership 
        /// before returning sensitive data like the coupon code.
        /// </remarks>
        /// <param name="couponId">The hashed ID of the coupon.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Detailed coupon information for the customer.</returns>
        [HttpGet("{couponId}")]
        [ProducesResponseType(typeof(CouponDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        #endregion
        public async Task<IActionResult> GetDetails([FromHashId] int couponId, CancellationToken ct)
        {
            var result = await Mediator.Send(new GetCouponDetailsQuery(couponId, User.GetCustomerId()), ct);
            return Ok(result);
        }
    }
}
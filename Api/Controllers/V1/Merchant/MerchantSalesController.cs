using Api.Attributes;
using Api.Extensions;
using Api.Models.Requests;
using Application.Common.Dtos;
using Application.Common.Models;
using Application.Features.Coupons.Commands.RedeemCoupon;
using Application.Features.Merchants.Queries.GetSalesHistory;
using Asp.Versioning;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace Api.Controllers.V1.Merchant
{
    [ApiVersion("1.0")]
    [Authorize(Roles = nameof(UserRole.Merchant))]
    [Route("api/v{version:apiVersion}/merchant/sales")]
    [Produces(MediaTypeNames.Application.Json)]
    public class MerchantSalesController : BaseApiController
    {
        #region GetHistory Documentation
        /// <summary>
        /// Retrieves the sales history and sold coupons for the logged-in merchant.
        /// </summary>
        /// <remarks>
        /// Allows filtering by coupon code and date ranges. Useful for financial reconciliation.
        /// </remarks>
        /// <param name="request">Filtering by CouponCode, StartDate, EndDate and Pagination.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A paginated list of sales history items.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(PaginatedList<SalesHistoryItemDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        #endregion
        public async Task<IActionResult> GetHistory([FromQuery] GetSalesHistoryRequest request, CancellationToken ct)
        {
            var secureQuery = request.ToQuery(User.GetMerchantId());

            var result = await Mediator.Send(secureQuery, ct);

            return Ok(result);
        }

        #region Redeem Documentation
        /// <summary>
        /// Redeems a purchased coupon.
        /// </summary>
        /// <remarks>
        /// This endpoint is typically triggered when a merchant scans a customer's QR code.
        /// It validates that the coupon belongs to the merchant and hasn't been used or expired.
        /// </remarks>
        /// <param name="couponId">The hashed ID of the coupon to redeem.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A success message upon successful redemption.</returns>
        [HttpPost("redeem/{couponId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        #endregion
        public async Task<IActionResult> Redeem([FromHashId] int couponId, CancellationToken ct)
        {
            var command = new RedeemCouponCommand(couponId, User.GetMerchantId());
            await Mediator.Send(command, ct);

            return Ok(new { Message = "Coupon successfully redeemed!" });
        }
    }
}
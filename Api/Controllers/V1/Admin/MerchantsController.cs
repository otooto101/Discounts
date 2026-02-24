using Api.Attributes;
using Api.Models.Requests;
using Application.Common.Dtos;
using Application.Common.Models;
using Application.Features.Merchants.Commands.CreateMerchant;
using Application.Features.Merchants.Commands.UpdateMerchant;
using Application.Features.Merchants.Queries.GetPagedMerchants;
using Asp.Versioning;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace Api.Controllers.V1.Admin
{
    [ApiVersion("1.0")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [Route("api/v{version:apiVersion}/merchants")]
    [Produces(MediaTypeNames.Application.Json)]
    public class MerchantsController : BaseApiController
    {
        #region GetPaged Documentation
        /// <summary>
        /// Retrieves a paginated list of all registered merchants.
        /// </summary>
        /// <remarks>
        /// Used by admins to browse, filter, and audit merchant partners. 
        /// Returns sensitive identifiers like IdentityId for administrative purposes.
        /// </remarks>
        /// <param name="request">Search parameters and page number.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A paginated list of merchant lookup records.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(PaginatedList<MerchantLookupDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        #endregion
        public async Task<IActionResult> GetPaged([FromQuery] GetMerchantsRequest request, CancellationToken ct = default)
        {
            var query = new GetPagedMerchantsQuery(request.SearchTerm, request.PageNumber, 10);
            var result = await Mediator.Send(query, ct);
            return Ok(result);
        }

        #region Create Documentation
        /// <summary>
        /// Onboards a new merchant into the system.
        /// </summary>
        /// <remarks>
        /// This creates both an Identity User (for login) and a Merchant record (for business logic).
        /// Default state upon creation is 'Active' unless otherwise specified in the domain layer.
        /// </remarks>
        /// <param name="command">Merchant account details including login and contact info.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The newly created Merchant ID and a success message.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        #endregion
        public async Task<IActionResult> Create([FromBody] CreateMerchantCommand command, CancellationToken ct)
        {
            var merchantId = await Mediator.Send(command, ct);

            return Ok(new
            {
                MerchantId = merchantId,
                Message = "Merchant account created successfully."
            });
        }

        #region Update Documentation
        /// <summary>
        /// Updates merchant business details and/or login credentials.
        /// </summary>
        /// <remarks>
        /// Providing a 'NewPassword' will trigger a password reset for the merchant's identity account.
        /// </remarks>
        /// <param name="merchantId">The unique integer ID of the merchant.</param>
        /// <param name="request">The updated business and credential info.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content on successful update.</returns>
        [HttpPut("{merchantId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        #endregion
        public async Task<IActionResult> Update(
            int merchantId,
            [FromBody] UpdateMerchantRequest request,
            CancellationToken ct)
        {
            var command = request.ToCommand(merchantId);

            await Mediator.Send(command, ct);

            return NoContent();
        }
    }
}
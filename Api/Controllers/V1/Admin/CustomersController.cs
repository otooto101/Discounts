using Api.Models.Requests;
using Application.Common.Dtos;
using Application.Common.Models;
using Application.Features.Customers.Commands.RegisterCustomer;
using Application.Features.Customers.Queries.GetPagedCustomers;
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
    [Route("api/v{version:apiVersion}/customers")]
    [Produces(MediaTypeNames.Application.Json)]
    public class CustomersController : BaseApiController
    {
        #region GetPaged Documentation
        /// <summary>
        /// Retrieves a paginated list of customers for administrative review.
        /// </summary>
        /// <remarks>
        /// This endpoint allows administrators to search and browse the entire customer base.
        /// </remarks>
        /// <param name="parameters">Search term and pagination settings.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A paginated list of customer lookup records.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(PaginatedList<CustomerLookupDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        #endregion
        public async Task<IActionResult> GetPaged(
            [FromQuery] CustomerSearchParameters parameters,
            CancellationToken ct)
        {
            var query = new GetPagedCustomersQuery(parameters);
            var pagedData = await Mediator.Send(query, ct);
            return Ok(pagedData);
        }

        #region Create Documentation
        /// <summary>
        /// Creates a new customer account manually via the admin panel.
        /// </summary>
        /// <remarks>
        /// Use this when an administrator needs to register a user on their behalf.
        /// </remarks>
        /// <param name="command">The registration details for the new customer.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A success message indicating account creation.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        #endregion
        public async Task<IActionResult> Create([FromBody] RegisterCustomerCommand command, CancellationToken ct)
        {
            var customerId = await Mediator.Send(command, ct);

            return CreatedAtAction(nameof(GetPaged), new { id = customerId }, new { Message = "Customer account created successfully." });
        }

        #region Update Documentation
        /// <summary>
        /// Updates an existing customer's profile information.
        /// </summary>
        /// <remarks>
        /// Allows administrators to correct user data or reset credentials.
        /// </remarks>
        /// <param name="customerId">The unique ID of the customer to update.</param>
        /// <param name="request">The updated profile details.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content on successful update.</returns>
        [HttpPut("{customerId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        #endregion
        public async Task<IActionResult> Update(
                    int customerId,
                    [FromBody] UpdateCustomerApiRequest request,
                    CancellationToken ct)
        {
            var command = request.ToCommand(customerId);

            await Mediator.Send(command, ct);

            return NoContent();
        }
    }
}
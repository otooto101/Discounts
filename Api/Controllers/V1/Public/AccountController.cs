using Application.Common.Dtos.User;
using Application.Features.ApiAuth.Commands.ApiLogin;
using Application.Features.Customers.Commands.RegisterCustomer;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace Api.Controllers.V1.Public
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/account")]
    [AllowAnonymous]
    [Produces(MediaTypeNames.Application.Json)]
    public class AccountController : BaseApiController
    {
        #region Login Documentation
        /// <summary>
        /// Authenticates a user and returns a JWT token alongside role and expiration details.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /api/v1/account/login
        ///     {
        ///        "email": "oto.test@discounts.ge",
        ///        "password": "StrongPassword123!"
        ///     }
        ///
        /// </remarks>
        /// <param name="command">The login credentials command.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>An authentication response containing the JWT, User Role, and Expiration time.</returns>
        [HttpPost("login")]
        // This is the senior move right here: typeof(AuthResponseDto)
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        #endregion
        public async Task<IActionResult> Login([FromBody] ApiLoginCommand command, CancellationToken ct)
        {
            var authResponse = await Mediator.Send(command, ct);

            return Ok(authResponse);
        }

        #region Register Documentation
        /// <summary>
        /// Registers a new customer account.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /api/v1/account/register
        ///     {
        ///        "firstName": "Oto",
        ///        "lastName": "Doe",
        ///        "email": "oto@discounts.ge",
        ///        "password": "StrongPassword123!"
        ///     }
        ///
        /// </remarks>
        /// <param name="command">The customer registration command.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A success message and the new CustomerId.</returns>
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        #endregion
        public async Task<IActionResult> Register([FromBody] RegisterCustomerCommand command, CancellationToken ct)
        {
            var customerId = await Mediator.Send(command, ct);

            return Ok(new
            {
                Message = "Account created successfully. You may now log in.",
                CustomerId = customerId
            });
        }
    }
}
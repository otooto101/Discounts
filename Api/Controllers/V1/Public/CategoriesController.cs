using Api.Models.Requests;
using Application.Features.Categories.Commands.CreateCategory;
using Application.Features.Categories.Commands.DeleteCategory;
using Application.Features.Categories.Commands.UpdateCategory;
using Application.Features.Categories.Queries.GetAllCategories;
using Asp.Versioning;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace Api.Controllers.V1.Public
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/categories")]
    [Produces(MediaTypeNames.Application.Json)]
    public class CategoriesController : BaseApiController
    {
        #region Get All
        /// <summary>
        /// Retrieves a list of all available categories.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A list of category DTOs.</returns>
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        #endregion
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var dtos = await Mediator.Send(new GetAllCategoriesQuery(), ct);
            return Ok(dtos);
        }

        #region Create
        /// <summary>
        /// Creates a new category.
        /// </summary>
        /// <remarks>
        /// **Restriction:** Only users with the 'Admin' role can perform this action.
        /// 
        /// Sample request:
        /// 
        ///     POST /api/v1/categories
        ///     {
        ///        "name": "Electronics"
        ///     }
        /// 
        /// </remarks>
        /// <param name="request">The category creation request containing the name.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The newly created category ID and Name.</returns>
        [HttpPost]
        [Authorize(Roles = nameof(UserRole.Admin))]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        #endregion
        public async Task<IActionResult> Create([FromBody] CategoryRequest request, CancellationToken ct)
        {
            var command = new CreateCategoryCommand(request.Name);
            var categoryId = await Mediator.Send(command, ct);

            return CreatedAtAction(nameof(GetAll), new { id = categoryId }, new { Id = categoryId, Name = request.Name });
        }

        #region Update
        /// <summary>
        /// Updates an existing category's name.
        /// </summary>
        /// <remarks>
        /// **Restriction:** Only users with the 'Admin' role can perform this action.
        /// </remarks>
        /// <param name="categoryId">The unique ID of the category to update.</param>
        /// <param name="request">The updated category details.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content on success.</returns>
        [HttpPut("{categoryId}")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        #endregion
        public async Task<IActionResult> Update(int categoryId, [FromBody] CategoryRequest request, CancellationToken ct)
        {
            var command = new UpdateCategoryCommand(categoryId, request.Name);
            await Mediator.Send(command, ct);

            // 204 NoContent is the standard for successful PUT requests
            return NoContent();
        }

        #region Delete
        /// <summary>
        /// Deletes an existing category.
        /// </summary>
        /// <remarks>
        /// **Restriction:** Only users with the 'Admin' role can perform this action.
        /// </remarks>
        /// <param name="categoryId">The unique ID of the category to delete.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content on success.</returns>
        [HttpDelete("{categoryId}")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        #endregion
        public async Task<IActionResult> Delete(int categoryId, CancellationToken ct)
        {
            await Mediator.Send(new DeleteCategoryCommand(categoryId), ct);

            return NoContent();
        }
    }
}
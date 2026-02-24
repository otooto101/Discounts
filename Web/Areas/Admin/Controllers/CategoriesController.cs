using Application.Features.Categories.Commands.CreateCategory;
using Application.Features.Categories.Commands.DeleteCategory;
using Application.Features.Categories.Commands.UpdateCategory;
using Application.Features.Categories.Queries.GetAllCategories;
using Domain.Enums;
using FormHelper;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Areas.Admin.Models;

namespace Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public class CategoriesController(ISender sender) : Controller
    {
        private readonly ISender _sender = sender;

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var dtos = await _sender.Send(new GetAllCategoriesQuery(), ct);

            var viewModel = new CategoriesIndexViewModel
            {
                Categories = dtos.Adapt<List<CategoryViewModel>>()
            };

            return View(viewModel);
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        [FormValidator]
        public async Task<IActionResult> Create(CategoriesIndexViewModel model, CancellationToken ct)
        {
            var command = new CreateCategoryCommand(model.Input.Name);

            await _sender.Send(command, ct);

            return FormResult.CreateSuccessResult("Category created successfully!", Url.Action(nameof(Index)));
        }

        [HttpPost("update")]
        [ValidateAntiForgeryToken]
        [FormValidator]
        public async Task<IActionResult> Update(CategoriesIndexViewModel model, CancellationToken ct)
        {
            var command = new UpdateCategoryCommand(model.Input.CategoryId!.Value, model.Input.Name);

            await _sender.Send(command, ct);

            return FormResult.CreateSuccessResult("Category updated successfully!", Url.Action(nameof(Index)));
        }

        [HttpPost("delete/{categoryId}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int categoryId, CancellationToken ct)
        {
            await _sender.Send(new DeleteCategoryCommand(categoryId), ct);

            return FormResult.CreateSuccessResult(
                "Category deleted successfully.",
                Url.Action(nameof(Index))
            );
        }
    }
}

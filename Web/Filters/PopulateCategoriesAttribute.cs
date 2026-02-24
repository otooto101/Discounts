using Application.Features.Categories.Queries.GetAllCategories;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Filters
{
    public class PopulateCategoriesAttribute : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var sender = context.HttpContext.RequestServices.GetRequiredService<ISender>();

            var categories = await sender.Send(new GetAllCategoriesQuery());

            var selectList = categories.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.Name
            }).ToList();

            if (context.Controller is Controller controller)
            {
                controller.ViewData["CategoryList"] = selectList;
            }

            await next();
        }
    }
}

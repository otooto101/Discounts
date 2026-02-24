using Application.Common.Models;
using Application.Features.Customers.Commands.RegisterCustomer;
using Application.Features.Customers.Commands.UpdateCustomer;
using Application.Features.Customers.Queries.GetPagedCustomers;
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
    [Route("Admin/Customers")]
    public class CustomersController(ISender sender) : Controller
    {
        private readonly ISender _sender = sender;

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] CustomerSearchParameters parameters, CancellationToken ct)
        {
            var query = parameters.Adapt<GetPagedCustomersQuery>();

            var pagedData = await _sender.Send(query, ct);

            return View(new CustomersIndexViewModel
            {
                Customers = pagedData,
                SearchTerm = parameters.SearchTerm
            });
        }

        [HttpGet("Create")]
        public IActionResult Create()
        {
            return View(new CreateCustomerViewModel());
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        [FormValidator]
        public async Task<IActionResult> Create(CreateCustomerViewModel model, CancellationToken ct)
        {
            var command = model.Adapt<RegisterCustomerCommand>();

            await _sender.Send(command, ct);

            return FormResult.CreateSuccessResult(
                "Customer account created successfully!",
                Url.Action(nameof(Index))
            );
        }

        [HttpPost("update")]
        [ValidateAntiForgeryToken]
        [FormValidator]
        public async Task<IActionResult> Update(UpdateCustomerInputModel model, CancellationToken ct)
        {
            var command = model.Adapt<UpdateCustomerCommand>();

            await _sender.Send(command, ct);

            return FormResult.CreateSuccessResult(
                "Customer profile updated successfully!",
                Url.Action(nameof(Index))
            );
        }
    }
}

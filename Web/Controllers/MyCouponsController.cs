using Application.Features.Coupons.Queries.GetCouponDetails;
using Application.Features.Coupons.Queries.GetMyCoupons;
using Domain.Enums;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Extensions;
using Web.Models.Coupons;

namespace Web.Controllers
{
    [Authorize(Roles = nameof(UserRole.Customer))]
    [Route("customer/coupons")]
    public class MyCouponsController(ISender sender) : Controller
    {
        private readonly ISender _sender = sender;

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] MyCouponsFilterViewModel filter, CancellationToken ct)
        {
            int customerId = User.GetCustomerId();
            var query = new GetMyCouponsQuery(customerId, filter.Tab, filter.PageNumber, 10);

            var dto = await _sender.Send(query, ct);
            var viewModel = dto.Adapt<MyCouponsViewModel>();

            return View(viewModel);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details([FromHashId] int id, CancellationToken ct)
        {
            int customerId = User.GetCustomerId();

            var couponDetails = await _sender.Send(new GetCouponDetailsQuery(id, customerId), ct);

            return View(couponDetails);
        }
    }
}
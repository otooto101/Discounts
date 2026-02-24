using Application.Features.Merchants.Queries.GetMerchantDashboard;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Extensions;

namespace Web.Areas.Merchant.Controllers
{
    [Area("Merchant")]
    [Authorize(Roles = nameof(UserRole.Merchant))]
    [Route("merchant")]
    public class DashboardController(ISender mediator) : Controller
    {
        private readonly ISender _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            int merchantId = User.GetMerchantId();

            var query = new GetMerchantDashboardQuery(merchantId);
            var result = await _mediator.Send(query, ct);

            return View(result);
        }
    }
}

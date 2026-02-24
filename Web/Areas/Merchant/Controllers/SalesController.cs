using Application.Features.Coupons.Commands.RedeemCoupon;
using Application.Features.Merchants.Queries.GetSalesHistory;
using Domain.Enums;
using Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Areas.Merchant.Models;
using Web.Extensions;

namespace Web.Areas.Merchant.Controllers
{
    [Area("Merchant")]
    [Authorize(Roles = nameof(UserRole.Merchant))]
    public class SalesController : Controller
    {
        private readonly ISender _sender;

        public SalesController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] GetSalesHistoryQuery query, CancellationToken ct)
        {
            var secureQuery = query with { MerchantId = User.GetMerchantId() };
            var result = await _sender.Send(secureQuery, ct);

            var viewModel = new SalesHistoryViewModel
            {
                Sales = result,
                Filters = query
            };

            return View(viewModel);
        }

        [HttpPost("Redeem/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Redeem([FromHashId] int id, CancellationToken ct)
        {
            try
            {
                int merchantId = User.GetMerchantId();

                var command = new RedeemCouponCommand(id, merchantId);
                await _sender.Send(command, ct);

                TempData["SuccessMessage"] = "Coupon successfully redeemed!";
            }
            catch (DomainValidationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while redeeming the coupon.";
            }

            return Ok(new { success = true, message = "Coupon successfully redeemed!" });
        }
    }
}
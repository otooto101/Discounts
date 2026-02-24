using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

using AdminDashboardCtrl = Web.Areas.Admin.Controllers.DashboardController;
using MerchantDashboardCtrl = Web.Areas.Merchant.Controllers.DashboardController;

namespace Web.Extensions
{
    public static class UserRoleExtensions
    {
        public static string GetRedirectUrl(this UserRole role, IUrlHelper urlHelper)
        {
            return role switch
            {
                // 100% Compile-time checked. No magic strings anywhere!
                UserRole.Admin => urlHelper.ActionFor<AdminDashboardCtrl>(nameof(AdminDashboardCtrl.Index)) ?? "/",
                UserRole.Merchant => urlHelper.ActionFor<MerchantDashboardCtrl>(nameof(MerchantDashboardCtrl.Index)) ?? "/",
                UserRole.Customer => urlHelper.ActionFor<HomeController>(nameof(HomeController.Index)) ?? "/",
                _ => urlHelper.ActionFor<HomeController>(nameof(HomeController.Index)) ?? "/"
            };
        }
    }
}

using Application.Features.Customers.Commands.RegisterCustomer;
using Application.Features.Users.Commands.Login;
using Application.Features.Users.Commands.Logout;
using FormHelper;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Extensions;
using Web.Models.Account;

namespace Web.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly ISender _sender;

        public AccountController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [FormValidator]
        public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken ct)
        {
            var command = model.Adapt<RegisterCustomerCommand>();

            await _sender.Send(command, ct);

            return FormResult.CreateSuccessResult(
                "Account created successfully! Redirecting to login...",
                Url.Action(nameof(Login))
            );
        }

        // GLOBAL LOGIN (For Everyone)
        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [FormValidator]
        public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct)
        {
            var command = model.Adapt<LoginCommand>();

            var role = await _sender.Send(command, ct);

            var redirectUrl = role.GetRedirectUrl(Url);

            return FormResult.CreateSuccessResult("Welcome back! Redirecting...", redirectUrl);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Logout(CancellationToken ct)
        {
            await _sender.Send(new LogoutCommand(), ct);

            return RedirectToAction(nameof(HomeController.Index), "Home");
        }
    }
}
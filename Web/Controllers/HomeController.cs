using Application.Features.Offers.Queries.GetActiveOffersDashboard;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Extensions;
using Web.Models.Offers;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly ISender _sender;

    public HomeController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? category, CancellationToken ct)
    {
        var redirectUrl = User.GetRedirectUrlByRole(Url);

        if (redirectUrl != null) 
            return LocalRedirect(redirectUrl);

        var query = new GetActiveOffersDashboardQuery(category);
        var dto = await _sender.Send(query, ct);
        var viewModel = dto.Adapt<ActiveOffersDashboardViewModel>();

        ViewBag.SelectedCategory = string.IsNullOrWhiteSpace(category) ? "All Categories" : category;

        return View(viewModel);
    }
    public IActionResult Privacy()
    {
        return View();
    }
}
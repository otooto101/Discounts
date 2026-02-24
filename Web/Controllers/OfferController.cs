using Application.Features.Categories.Queries.GetAllCategories;
using Application.Features.Offers.Queries.GetOfferDetails;
using Application.Features.Offers.Queries.GetPaginatedOffers;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Web.Extensions;
using Web.Models.Offers;

namespace Web.Controllers
{
    public class OfferController(ISender sender) : Controller
    {
        private readonly ISender _sender = sender;

        [HttpGet]
        public async Task<IActionResult> Details([FromHashId] int id, CancellationToken ct)
        {
            var query = new GetOfferDetailsQuery(id);
            var result = await _sender.Send(query, ct);

            return View(result);
        }

        [HttpGet("offers")]
        public async Task<IActionResult> Browse([FromQuery] GetOffersQuery query, CancellationToken ct)
        {
            var offersTask = this.SendInParallelAsync(query, ct);
            var categoriesTask = this.SendInParallelAsync(new GetAllCategoriesQuery(), ct);

            await Task.WhenAll(offersTask, categoriesTask);

            var viewModel = new BrowseOffersViewModel
            {
                Offers = offersTask.Result,
                Categories = categoriesTask.Result,
                Query = query
            };

            return View(viewModel);
        }
    }
}
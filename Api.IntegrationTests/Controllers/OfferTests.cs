using Api.IntegrationTests.Abstractions;
using Application.Common.Dtos;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace Api.IntegrationTests.Controllers
{
    public class OfferPublicTests(WebApplicationFactory<Program> factory) : BaseIntegrationTest(factory)
    {
        #region Public Details Test
        [Fact]
        public async Task GetDetails_ShouldReturnOffer_WhenHashedIdMatchesDatabase()
        {
            var category = new Category("Electronics");
            var merchant = new Merchant(Guid.NewGuid().ToString(), "Oto's Tech", "oto@tech.ge");
            DbContext.Categories.Add(category);
            DbContext.Merchants.Add(merchant);
            await DbContext.SaveChangesAsync();

            var offer = new Offer(
                "Gaming Mouse",
                "RGB Lighting",
                100,
                80,
                50,
                DateTime.UtcNow,
                DateTime.UtcNow.AddDays(7),
                merchant.MerchantId,
                category.CategoryId);

            offer.Approve(); // Must be active to show in public API
            DbContext.Offers.Add(offer);
            await DbContext.SaveChangesAsync();

            string hashedId = HashIdService.Encode(offer.OfferId);

            var response = await Client.GetAsync($"/api/v1/offers/{hashedId}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = await response.Content.ReadFromJsonAsync<OfferDetailsDto>();

            Assert.NotNull(result);
            Assert.Equal("Gaming Mouse", result.Title);
            Assert.Equal(hashedId, result.OfferId);
        }
        #endregion
    }
}
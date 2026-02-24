using Api.Models.Requests;
using Application.Common.Mappings;
using Application.Features.Customers.Commands.UpdateCustomer;
using Application.Features.Customers.Queries.GetPagedCustomers;
using Application.Features.Offers.Commands.CreateOffer;
using Application.Features.Offers.Commands.PurchaseOffer;
using Application.Features.Offers.Commands.UpdateOffer;
using Application.Interfaces;
using Mapster;

namespace Api.Mappings
{
    public static class ApiMappingConfig
    {
        public static void Configure(this IServiceProvider services)
        {
            var hashIdService = services.GetRequiredService<IHashIdService>();

            // 2. Initialize all your core Application layer mappings (Entities <-> DTOs)
            // This is the most important line, as it keeps all your MediatR handlers working perfectly.
            MappingConfig.Configure(hashIdService);

            // 3. Define API-Specific Mappings (Request payloads -> Commands/Queries)
            // Notice: There are NO ViewModels or SelectListItems here!
            TypeAdapterConfig<UpdateOfferApiRequest, UpdateOfferCommand>.NewConfig()
                .Ignore(dest => dest.OfferId)       // We get this from the URL route
                .Ignore(dest => dest.MerchantId)    // We get this from the JWT
                .Ignore(dest => dest.ImageFileName); // Handled by MVC, ignored by API

            // Add this inside your Configure method
            TypeAdapterConfig<CreateOfferRequest, CreateOfferCommand>.NewConfig()
                .Ignore(dest => dest.MerchantId)     // We set this manually in the controller
                .Ignore(dest => dest.ImageFileName)  // Handled inside the MediatR Handler
                .Map(dest => dest.NewImageBase64, src => src.ImageBase64);

            TypeAdapterConfig<PurchaseOfferRequest, PurchaseOfferCommand>.NewConfig()
                .Ignore(dest => dest.OfferId)   // Injected from Route via [FromHashId]
                .Ignore(dest => dest.CustomerId); // Injected from JWT Claims

            TypeAdapterConfig<UpdateCustomerApiRequest, UpdateCustomerCommand>.NewConfig()
                .Ignore(dest => dest.CustomerId);

            // Example: If an API client sends a JSON body to create a customer, Mapster maps it to the Command.
            // TypeAdapterConfig<CreateCustomerRequest, RegisterCustomerCommand>.NewConfig();

            // Example: If an API client sends query parameters (?searchTerm=john&page=1), map it to the MediatR Query.
            // TypeAdapterConfig<CustomerSearchRequest, GetPagedCustomersQuery>.NewConfig()
            //     .ConstructUsing(src => new GetPagedCustomersQuery(src));

            // Note: For simple Commands (like DeleteOfferCommand), you don't even need mappings.
            // Your API controller can just instantiate the Command directly from the route parameters.
        }
    }
}
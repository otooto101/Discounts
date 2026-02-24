using Application.Common.Dtos;

using Application.Common.Mappings;

using Application.Common.Models;

using Application.Features.Customers.Commands.RegisterCustomer;

using Application.Features.Customers.Commands.UpdateCustomer;

using Application.Features.Customers.Queries.GetPagedCustomers;

using Application.Features.Offers.Commands.CreateOffer;

using Application.Features.Offers.Commands.UpdateOffer;

using Application.Interfaces;

using Mapster;

using Microsoft.AspNetCore.Mvc.Rendering;

using Web.Areas.Admin.Models;

using Web.Areas.Merchant.Models;

using Web.Models.Coupons;



namespace Web.Mappings

{

    public static class WebMappingConfig

    {

        public static void Configure(this IServiceProvider services)

        {

            var hashIdService = services.GetRequiredService<IHashIdService>();



            MappingConfig.Configure(hashIdService);



            // Define Web-Specific Mappings (DTO -> ViewModel)



            TypeAdapterConfig<CategoryDto, SelectListItem>.NewConfig()

                .Map(dest => dest.Value, src => src.CategoryId.ToString())

                .Map(dest => dest.Text, src => src.Name);



            TypeAdapterConfig<RecentOfferBriefDto, RecentOfferViewModel>

                .NewConfig()

                .Map(dest => dest.MerchantName, src => src.MerchantCompanyName);



            TypeAdapterConfig<AdminDashboardDto, AdminDashboardViewModel>

                .NewConfig()

                .Map(dest => dest.UserStats, src => new UserStatsViewModel

                {

                    TotalUsers = src.TotalUsers,

                    TotalMerchants = src.TotalMerchants,

                    TotalCustomers = src.TotalCustomers

                })

                .Map(dest => dest.OfferStats, src => new OfferStatsViewModel

                {

                    TotalOffers = src.TotalOffers,

                    ApprovedOffers = src.ApprovedOffers,

                    PendingOffers = src.PendingOffers

                });



            TypeAdapterConfig<MyCouponsDto, MyCouponsViewModel>.NewConfig()

                .Map(dest => dest.CurrentTab, src => src.CurrentTab.ToString().ToLower());



            TypeAdapterConfig<MerchantOfferDetailsDto, EditOfferViewModel>.NewConfig()

                .Map(dest => dest.OfferId, src => src.OfferId)

                .Map(dest => dest.ExistingImageFile, src => src.ImageFile)

                .Map(dest => dest.Stock, src => src.InitialCouponsCount);



            TypeAdapterConfig<EditOfferViewModel, UpdateOfferCommand>.NewConfig()

                .Ignore(dest => dest.OfferId);



            TypeAdapterConfig<CreateOfferViewModel, CreateOfferCommand>.NewConfig()

                .Ignore(dest => dest.ImageFileName)

                .Ignore(dest => dest.MerchantId);



            TypeAdapterConfig<PaginatedList<AdminOfferListItemDto>, PaginatedList<AdminOfferListItemViewModel>>.NewConfig()

                .MapWith(src => new PaginatedList<AdminOfferListItemViewModel>(

                    src.Items.Adapt<List<AdminOfferListItemViewModel>>(),

                    src.TotalCount,

                    src.PageNumber,

                    src.TotalPages == 0 ? 10 : (int)Math.Ceiling((double)src.TotalCount / src.TotalPages)));



            TypeAdapterConfig<CustomerSearchParameters, GetPagedCustomersQuery>.NewConfig()

                .ConstructUsing(src => new GetPagedCustomersQuery(src));



            TypeAdapterConfig<CreateCustomerViewModel, RegisterCustomerCommand>.NewConfig();



            TypeAdapterConfig<UpdateCustomerInputModel, UpdateCustomerCommand>.NewConfig();

            TypeAdapterConfig<CreateOfferViewModel, CreateOfferCommand>.NewConfig()
                .ConstructUsing(src => new CreateOfferCommand(
                    src.Title,
                    src.Description,
                    src.CategoryId.GetValueOrDefault(),
                    src.Stock.GetValueOrDefault(),
                    src.OriginalPrice.GetValueOrDefault(),
                    src.DiscountedPrice.GetValueOrDefault(),
                    src.StartDate.GetValueOrDefault(),
                    src.EndDate.GetValueOrDefault(),
                    0,
                    null,
                    null
                ))
                .Ignore(dest => dest.ImageFileName)
                .Ignore(dest => dest.MerchantId);
        }

    }

}
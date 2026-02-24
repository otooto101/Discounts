using Application.Common.Dtos;
using Application.Common.Helpers;
using Application.Common.Models;
using Application.Features.Admin.Queries.GetOffers;
using Application.Features.Merchants.Queries.GetMerchantOffers;
using Application.Features.Offers.Commands.CreateOffer;
using Application.Features.Offers.Commands.UpdateOffer;
using Application.Features.Offers.Queries.GetActiveOffersDashboard;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Models;
using Mapster;

namespace Application.Common.Mappings
{
    public class MappingConfig
    {

        public static void Configure(IHashIdService hashIdService)
        {
            // --- Statistics ---
            TypeAdapterConfig<OfferCounts, MerchantStatsDto>.NewConfig()
                .Map(dest => dest.TotalOffers, src => src.Total)
                .Map(dest => dest.ActiveOffers, src => src.Approved)
                .Map(dest => dest.PendingOffers, src => src.Pending)
                .Map(dest => dest.RejectedOffers, src => src.Rejected);

            TypeAdapterConfig<Offer, RecentOfferDto>.NewConfig()
                .Map(dest => dest.OfferId, src => hashIdService.Encode(src.OfferId))
                .Map(dest => dest.ImageUrl, src => AssetHelper.GetImageUrl(src.ImageFile))
                .Map(dest => dest.Status, src => src.Status.ToString())
                .Map(dest => dest.TotalCoupons, src => src.Inventory.InitialCouponsCount)
                .Map(dest => dest.AvailableCoupons, src => src.Inventory.AvailableCouponsCount);

            TypeAdapterConfig<Offer, MerchantRecentOfferDto>.NewConfig()
                .Map(dest => dest.OfferId, src => hashIdService.Encode(src.OfferId))
                .Map(dest => dest.TotalStock, src => src.Inventory != null ? src.Inventory.InitialCouponsCount : 0)
                .Map(dest => dest.AvailableStock, src => src.Inventory != null ? src.Inventory.AvailableCouponsCount : 0)
                .Map(dest => dest.Date, src => src.StartDate)
                .Map(dest => dest.ImageFile, src => AssetHelper.GetImageUrl(src.ImageFile));

            TypeAdapterConfig<Offer, MerchantOfferDto>.NewConfig()
                .Map(dest => dest.ImageUrl, src => AssetHelper.GetImageUrl(src.ImageFile))
                .Map(dest => dest.CategoryName, src => src.Category != null ? src.Category.Name : "Uncategorized")
                .Map(dest => dest.AvailableStock, src => src.Inventory != null ? src.Inventory.AvailableCouponsCount : 0)
                .Map(dest => dest.Status, src => src.Status.ToString())
                .Map(dest => dest.OfferId, src => hashIdService.Encode(src.OfferId));

            TypeAdapterConfig<CreateOfferCommand, Offer>.NewConfig()
                .ConstructUsing(src => new Offer(
                    src.Title,
                    src.Description,
                    src.OriginalPrice,
                    src.DiscountedPrice,
                    src.Stock,
                    src.StartDate,
                    src.EndDate,
                    src.MerchantId,
                    src.CategoryId,
                    src.ImageFileName
                ));

            // --- Brief Info ---
            TypeAdapterConfig<Offer, RecentOfferBriefDto>
                .NewConfig()
                .Map(dest => dest.OfferId, src => hashIdService.Encode(src.OfferId))
                .Map(dest => dest.MerchantCompanyName, src => src.Merchant.CompanyName)
                .Map(dest => dest.ImageUrl, src => AssetHelper.GetImageUrl(src.ImageFile));

            // --- Dashboard Cards ---
            TypeAdapterConfig<Offer, CustomerOfferCardDto>.NewConfig()
                .Map(dest => dest.OfferId, src => hashIdService.Encode(src.OfferId))
                .ConstructUsing(src => new CustomerOfferCardDto(
                    hashIdService.Encode(src.OfferId),
                    src.Category.Name,
                    src.Title,
                    src.Description,
                    AssetHelper.GetImageUrl(src.ImageFile),
                    src.OriginalPrice,
                    src.DiscountedPrice,
                    src.Inventory.AvailableCouponsCount
                ));


            // --- Offer Details ---
            TypeAdapterConfig<Offer, OfferDetailsDto>.NewConfig()
                .Map(dest => dest.OfferId, src => hashIdService.Encode(src.OfferId))
                .ConstructUsing(src => new OfferDetailsDto(
                    hashIdService.Encode(src.OfferId),
                    src.Title,
                    src.Description,
                    AssetHelper.GetImageUrl(src.ImageFile),
                    src.OriginalPrice,
                    src.DiscountedPrice,
                    src.Category.Name,
                    src.Merchant.CompanyName,
                    src.Inventory.AvailableCouponsCount,
                    src.EndDate
                ));

            TypeAdapterConfig<Coupon, CouponDetailsDto>.NewConfig()
                .Map(dest => dest.CouponId, src => hashIdService.Encode(src.CouponId))
                .Map(dest => dest.OfferTitle, src => src.Offer.Title)
                .Map(dest => dest.MerchantName, src => src.Offer.Merchant.CompanyName)
                .Map(dest => dest.PricePaid, src => src.Offer.DiscountedPrice)
                .Map(dest => dest.ExpiryDate, src => src.Offer.EndDate)
                .Map(dest => dest.ImageUrl, src => AssetHelper.GetImageUrl(src.Offer.ImageFile));

            TypeAdapterConfig<Offer, OfferDto>.NewConfig()
                .Map(dest => dest.OfferId, src => hashIdService.Encode(src.OfferId))
                .Map(dest => dest.CategoryName, src => src.Category.Name)
                .Map(dest => dest.InitialStock, src => src.Inventory.InitialCouponsCount)
                .Map(dest => dest.AvailableCouponsCount, src => src.Inventory.AvailableCouponsCount)
                .Map(dest => dest.ImageUrl, src => AssetHelper.GetImageUrl(src.ImageFile));

            TypeAdapterConfig<Offer, AdminOfferDetailsDto>.NewConfig()
                .Map(dest => dest.OfferId, src => hashIdService.Encode(src.OfferId))
                .Map(dest => dest.ImageUrl, src => AssetHelper.GetImageUrl(src.ImageFile))
                .Map(dest => dest.MerchantName, src => src.Merchant.CompanyName)
                .Map(dest => dest.MerchantEmail, src => src.Merchant.ContactEmail)
                .Map(dest => dest.CategoryName, src => src.Category != null ? src.Category.Name : "Uncategorized")
                .Map(dest => dest.TotalStock, src => src.Inventory != null ? src.Inventory.InitialCouponsCount : 0)
                .Map(dest => dest.AvailableStock, src => src.Inventory != null ? src.Inventory.AvailableCouponsCount : 0);

            TypeAdapterConfig<Coupon, CouponListItemDto>.NewConfig()
                .Map(dest => dest.CouponId, src => hashIdService.Encode(src.CouponId))
                .Map(dest => dest.OfferTitle, src => src.Offer.Title)
                .Map(dest => dest.ExpiryDate, src => src.Offer.EndDate)
                .Map(dest => dest.Status, src =>
                (src.Status == CouponStatus.Active && src.Offer != null && src.Offer.EndDate < DateTime.UtcNow)
                    ? CouponStatus.Expired
                    : src.Status);

            TypeAdapterConfig.GlobalSettings.Default.ShallowCopyForSameType(true); // to transfer data from Class to Record!! by convention i mean

            // --- Merchant Offer Details ---
            TypeAdapterConfig<Offer, MerchantOfferDetailsDto>.NewConfig()
                .Map(dest => dest.OfferId, src => hashIdService.Encode(src.OfferId))
                .Map(dest => dest.CategoryName, src => src.Category != null ? src.Category.Name : "Uncategorized")
                .Map(dest => dest.InitialCouponsCount, src => src.Inventory != null ? src.Inventory.InitialCouponsCount : 0)
                .Map(dest => dest.AvailableCouponsCount, src => src.Inventory != null ? src.Inventory.AvailableCouponsCount : 0)
                .Map(dest => dest.ImageFile, src => AssetHelper.GetImageUrl(src.ImageFile));

            TypeAdapterConfig<UpdateOfferCommand, OfferUpdateModel>.NewConfig()
                .Ignore(dest => dest.OriginalPrice)
                .Ignore(dest => dest.DiscountedPrice)
                .Ignore(dest => dest.StartDate)
                .Ignore(dest => dest.ImageFileName); // <-- Add this!
            
            TypeAdapterConfig<GetMerchantOffersQuery, OfferSearchParameters>.NewConfig()
                .Map(dest => dest.Status, src =>
                    string.IsNullOrEmpty(src.Status) ? (OfferStatus?)null : Enum.Parse<OfferStatus>(src.Status, true))
                .Map(dest => dest.SortBy, _ => OfferSortOption.Newest)
                .Map(dest => dest.IncludeExpired, _ => true);

            TypeAdapterConfig<Coupon, SalesHistoryItemDto>.NewConfig()
                .Map(dest => dest.CouponId, src => hashIdService.Encode(src.CouponId))
                .Map(dest => dest.CustomerName, src => $"{src.Customer.FirstName} {src.Customer.LastName}")
                .Map(dest => dest.DiscountTitle, src => src.Offer.Title)
                .Map(dest => dest.Price, src => src.Offer.DiscountedPrice)
                .Map(dest => dest.CouponCode, src => src.Code)
                .Map(dest => dest.PurchaseDate, src => src.PurchasedAt)
                .Map(dest => dest.Status, src => src.Status.ToString());

            TypeAdapterConfig<Offer, AdminOfferListItemDto>.NewConfig()
                .Map(dest => dest.OfferId, src => hashIdService.Encode(src.OfferId))
                .Map(dest => dest.MerchantName, src => src.Merchant.CompanyName)
                .Map(dest => dest.CategoryName, src => src.Category != null ? src.Category.Name : "Uncategorized")
                .Map(dest => dest.ImageUrl, src => AssetHelper.GetImageUrl(src.ImageFile));

            TypeAdapterConfig<GetAdminOffersQuery, OfferSearchParameters>.NewConfig()
                .Map(dest => dest.SortBy, _ => OfferSortOption.Newest);

            TypeAdapterConfig<Customer, CustomerLookupDto>.NewConfig()
                .Ignore(dest => dest.Email)
                .Ignore(dest => dest.IsActive);

            TypeAdapterConfig<GlobalSettingsCacheDto, GlobalSetting>.NewConfig()
                .MapToConstructor(true);

            TypeAdapterConfig<OfferCounts, AdminDashboardDto>.NewConfig()
                .Map(dest => dest.ApprovedOffers, src => src.Approved)
                .Map(dest => dest.PendingOffers, src => src.Pending)
                .Map(dest => dest.TotalOffers, src => src.Approved + src.Pending + src.Rejected);

            TypeAdapterConfig<UserStatisticsDto, AdminDashboardDto>.NewConfig()
                .Map(dest => dest.TotalMerchants, src => src.Merchants)
                .Map(dest => dest.TotalCustomers, src => src.Customers)
                .Map(dest => dest.TotalUsers, src => src.Total);

        }
    }
}
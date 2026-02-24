namespace Domain.Constants
{
    public static class DomainErrors
    {
        public static class Shared
        {
            public const string InvalidId = "Invalid ID provided.";
            public const string DurationPositive = "Duration must be positive.";
            public const string NotFound = "{0} was not found.";
            public const string PasswordComplexity = "Password must be at least 6 characters and contain one uppercase letter and one number.";
            public const string StartDateInFuture = "Start date cannot be in the future.";
            public const string Unauthorized = "You do not have permission to perform this action.";
        }
        public static class Category
        {
            public const string NameEmpty = "Category name cannot be empty.";
        }
        public static class Merchant
        {
            public const string IdentityRequired = "Identity is required.";
            public const string CompanyNameRequired = "Company Name is required.";
            public const string EmailRequired = "Email is required.";
        }
        public static class Customer
        {
            public const string IdentityRequired = "Identity ID is required.";
            public const string FirstNameRequired = "First name is required.";
            public const string LastNameRequired = "Last name is required.";
        }
        public static class Coupon
        {
            public const string InvalidCustomerId = "Invalid Customer ID.";
            public const string InvalidOfferId = "Invalid Offer ID.";
            public const string OfferExpired = "This offer has expired.";
            public const string CouponExpired = "This coupon is expired.";
            public const string AlreadyRedeemedTemplate = "Coupon {0} has already been used on {1}.";
        }
        public static class Inventory
        {
            public const string StockPositive = "Stock must be positive.";
            public const string SoldOutTemplate = "The offer '{0}' is sold out.";
            public const string ReduceStockErrorTemplate = "Cannot reduce stock to {0}. {1} items are already currently reserved/sold.";
        }
        public static class Offer
        {
            public const string TitleRequired = "Title cannot be empty.";
            public const string PricePositive = "Price must be positive.";
            public const string DiscountTooHigh = "Discount price must be lower than original.";
            public const string InvalidDateRange = "Start date must be before end date.";
            public const string EditWindowExpired = "Edit window expired.";
            public const string RejectionReasonRequired = "Rejection reason required.";
            public const string CannotExpireYet = "Cannot expire an offer that has not reached its end date.";
            public const string DeleteSoldOffer = "Cannot delete an offer that has sold coupons. Please use 'End Early' instead.";
            public const string EndEarlyInvalidStatus = "Only Active or Pending offers can be ended early.";
            public const string InvalidStatus = "The provided status filter is invalid.";
            public const string DeleteOfferPermission = "You do not have permission to delete this offer.";
            public const string NotFoundOrAccessDenied = "Offer not found or access denied.";

            // Templates for Concrete Exceptions
            public const string InvalidStatusTemplate = "Cannot perform '{0}' because offer is currently '{1}'.";
            public const string ExpiredTemplate = "Offer {0} expired on {1:d}.";
        }
        public static class Reservation
        {
            public const string InvalidCustomerId = "Invalid customer ID.";
            public const string InvalidOfferId = "Invalid offer ID.";
            public const string Expired = "Your reservation has expired. Please try reserving again.";
            public const string AlreadyReserved = "You already have an active reservation for this offer.";
        }
        public static class GlobalSetting
        {
            public const string BookingDurationPositive = "Booking duration must be at least 1 minute.";
            public const string MerchantPeriodNotNegative = "Merchant edit period cannot be negative.";
            public const string BookingDurationRange = "Booking duration must be between 5 and 1440 minutes.";
            public const string MerchantPeriodRange = "Merchant edit period must be between 0 and 168 hours.";
        }
        public static class Payment
        {
            public const string CardExpired = "The card has expired.";
            public const string InvalidFormat = "Invalid {0} format.";
        }
        public static class System
        {
            public const string SettingsNotInitialized = "Critical Infrastructure Error: Global Settings have not been initialized in the database.";
        }
        public static class Auth
        {
            public const string InvalidCredentials = "Invalid email or password.";
            public const string AccountLocked = "This account has been locked due to too many failed attempts.";
        }
    }
}
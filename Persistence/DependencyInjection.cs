using Application.Common.Extensions;
using Application.Common.Models;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Repositories;
using Persistence.Transactions;
using Persistence.UnitOfWork;

namespace Persistence
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            var settings = configuration.GetAndValidateConnectionSettings();

            services.AddDbContext<DiscountsDbContext>(options =>
                options.UseSqlServer(settings.DiscountsDbConnection));

            services.AddDbContext<AppIdentityDbContext>(options =>
                options.UseSqlServer(settings.DiscountsDbConnection));

            // Repositories
            services.AddScoped<IOfferRepository, OfferRepository>();
            services.AddScoped<ICouponRepository, CouponRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IGlobalSettingsRepository, GlobalSettingsRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IDiscountsUnitOfWork, DiscountsUnitOfWork>();
            services.AddScoped<IReservationRepository, ReservationRepository>();
            services.AddScoped<IMerchantRepository, MerchantRepository>();

            services.AddScoped<ITransactionCoordinator, TransactionCoordinator>();

            return services;
        }
    }
}